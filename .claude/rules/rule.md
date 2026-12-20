# Coding rules for webApi

These rules apply to all **new or changed** code in this repository. Existing code that breaks a rule is legacy: don't copy its pattern, and don't rewrite it unless the user asks. Mention any violation you notice.

## 1. REST API

**Resources are plural nouns; the HTTP verb is the action.** The URL names *what*, the verb says *what to do with it*. Clients can then guess every route.

```
✓ GET    api/Products            ✗ GET  api/Products/getAll
✓ GET    api/Products/5          ✗ GET  api/getProduct?id=5
✓ POST   api/Products            ✗ POST api/Products/add
✓ PUT    api/Products/5          ✗ POST api/Products/update/5
✓ DELETE api/Products/5          ✗ GET  api/Products/delete/5
✓ GET    api/Orders/5/items      (sub-resource)
```

- Controllers use `[Route("api/[controller]")]` with a plural controller name (`ProductsController`).
- Constrain route ids: `[HttpGet("{id:int}")]`. A non-numeric id then returns 404 instead of reaching the action.
- Filtering, sorting and paging go in the query string (`?name=&minPrice=&position=1&skip=8`), never in the path.
- GET never changes data. GET, PUT and DELETE are idempotent: repeating them has the same effect as doing them once.

**Status codes say what happened:**

| Action | Success | Failure |
|---|---|---|
| GET all | `200 Ok(list)`, an empty list rather than 204 | — |
| GET by id | `200 Ok(dto)` | `404 NotFound()` |
| POST | `201 CreatedAtAction(nameof(GetById), new { id = created.Id }, dto)` | `400 BadRequest()` invalid, `409 Conflict()` duplicate |
| PUT `{id}` | `200 Ok(dto)` | `404 NotFound()` missing, `400 BadRequest()` invalid |
| DELETE `{id}` | `204 NoContent()` | `404 NotFound()` |

- The `Location` header from `CreatedAtAction` must point to the **new resource's own id**.
- Legacy: `UsersController` and `OrdersController` return 204 when a resource is missing. New code returns 404.

**Bodies are DTOs, never entities.** Entities leak fields (passwords) and cause JSON reference cycles. A request DTO has no `Id`: on PUT, the id comes from the route.

## 2. Clean Code — naming

| What | Style | Example |
|---|---|---|
| Types, methods, properties, constants, record parameters | `PascalCase` | `OrderService`, `GetByIdAsync`, `ProductName`, `MinPasswordScore` |
| Locals and parameters | `camelCase` | `createdOrder`, `productId` |
| Private fields | `_camelCase` | `private readonly IOrderService _orderService;` |
| Interfaces | `I` + PascalCase | `IOrderRepository` |
| Async methods | end with `Async` | `AddOrderAsync` |

- Use `_field`, not `this.field`. Legacy code uses `this.x`; new code uses `_x`.
- **Names say what something is or does.** Reading the name should make the comment unnecessary.
  `✗ x, temp, data, obj, added, orderdtoget` → `✓ createdOrder, orderResponse, existingUser`
- **Classes are nouns** (`OrderService`, `ProductRepository`). **Methods are verbs** (`CreateOrder`, `ValidatePassword`, `GetByIdAsync`). **Booleans are questions** (`isValid`, `hasItems`, `canDelete`, `exists`).
- Collections are plural (`products`); single items are singular (`product`).
- Avoid unclear abbreviations (`prdSvc`, `ordDto`). Common ones are fine (`id`, `dto`, `db`).
- Use one word for one concept: if it is `Get` everywhere, don't mix in `Fetch` or `Retrieve`.

## 3. Clean Code — functions and structure

- **One function, one job.** Keep it short enough to read at a glance. If you need "and" to describe it, split it.
- **Few parameters**, about three at most. More than that belong in a record/DTO.
- **Guard clauses instead of nesting.** Handle the failure first and return early:
  ```csharp
  if (product == null) return NotFound();
  return Ok(_mapper.Map<ProductDTO>(product));
  ```
- **No magic numbers or strings.** Name them: `private const int MinPasswordScore = 3;`
- **Each layer does its own job:**
  - Controller: maps DTO ⇄ entity, calls one service method, returns a status. No business logic.
  - Service: business rules and validation.
  - Repository: database access only.
- Inject dependencies through the constructor into `private readonly` fields. Don't inject what isn't used.
- Use async all the way: no `.Result`, no `.Wait()`, and no sync EF calls (`ToList`, `SaveChanges`, `Find`).
- DRY: extract code that really repeats. Don't build abstractions for code that is used once.

## 4. Errors and exceptions

- **Don't swallow exceptions.** No empty `catch`. No `catch` that returns `null` or a default and hides what went wrong.
- If you catch only to log or add context, **rethrow with `throw;`**. `throw ex;` resets the stack trace.
  ```csharp
  catch (DbUpdateException ex)
  {
      _logger.LogError(ex, "Saving order for user {UserId} failed", order.UserId);
      throw;
  }
  ```
- Expected failures (invalid input, resource not found) are not exceptions. The service returns `null` or `false`, and the controller turns that into 400 or 404.

## 5. Comments

- **Comment why, not what.** Good names explain what the code does. A comment is for what the code can't say: a business reason, a constraint, a workaround.
  ```csharp
  ✗ // add the order to the db
  ✓ // Reload with items: the response needs ProductName, which AddAsync doesn't populate.
  ```
- **Delete commented-out code.** Git keeps the history.
- **Delete unused `using` directives** in every file you edit.
- Delete the Visual Studio template comments (`// GET api/<ProductsController>/5`, the `go.microsoft.com` link).
