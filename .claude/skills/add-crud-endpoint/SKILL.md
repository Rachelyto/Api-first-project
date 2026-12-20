---
name: add-crud-endpoint
description: Add or complete a GET / POST / PUT / DELETE endpoint in this webApi project (ASP.NET Core, layered Controller -> Service -> Repository, DTO records, AutoMapper), wiring every layer with async/await and AutoMapper, following the project's REST and Clean Code rules. Use this whenever the user asks to add an endpoint ("and-point"), a create/update/delete/get-by-id action, a new controller, or to fill in a stub action like `public void Post([FromBody] string value)` — even if they only name one layer or one entity (e.g. "add create for Category", "complete Put in ProductsController", "make delete work for orders").
---

# Add a CRUD endpoint (async + AutoMapper)

**All code written here follows [`.claude/rules/rule.md`](../../rules/rule.md)** (REST routes and status codes, naming, exceptions, comments). Read it first if it isn't already in context. This skill covers *how to wire the layers*. The rules file covers *how the code must look*.

Adding one endpoint here touches up to seven files across four projects. Each one is small, but missing any one breaks the request at runtime instead of at compile time (a missing DI registration, a record parameter AutoMapper can't fill, a navigation property that is `null` because it wasn't `Include`d). So work through the layers in order and finish with a build.

```
webAPI/Controllers  ->  Services (namespace Service)  ->  Repository  ->  Entities (namespace Entity)
                              \-> DTO (namespace DTO)
```

Controllers speak **DTOs**, services and repositories speak **entities**, and AutoMapper converts between them **in the controller only**.

## 1. Understand the request

- Which entity (`Entities/X.cs`) and which actions: GET all, GET by id, POST, PUT, DELETE.
- Read the entity, the DTO file in `DTO/`, the controller, and `IXRepository` / `IXService` if they exist. Reuse what is already there. Many controllers still have the Visual Studio template stubs. **Replace** a stub instead of adding a second action on the same route.
- Note which navigation properties the response needs (e.g. `Product.Category.CategoryName`). They decide the `.Include(...)` calls in step 2.
- Existing classes use `this.field` and non-`Async` names. Don't rename them. Use the rule.md style in the methods you add, and match the existing name when you call an existing method.

## 2. Repository — `Repository/IXRepository.cs` + `Repository/XRepository.cs`

Add each signature to the interface too. Check the real `DbSet` name in `Repository/MyStoreDBContext.cs`, don't guess the plural.

```csharp
public class XRepository : IXRepository
{
    private readonly MyStoreDBContext _dbContext;

    public XRepository(MyStoreDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<X> GetByIdAsync(int id)
    {
        return await _dbContext.Xs.FindAsync(id);
        // the response needs navigation data? use:
        // return await _dbContext.Xs.Include(x => x.Nav).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<X> AddAsync(X newX)
    {
        await _dbContext.Xs.AddAsync(newX);
        await _dbContext.SaveChangesAsync();
        return newX;
        // if the response reads navigation data, reload it (see OrderRepository.AddOrder):
        // return await _dbContext.Xs.Include(x => x.Nav).FirstAsync(x => x.Id == newX.Id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        // AnyAsync doesn't track the entity, so a following Update with a new instance of the same key won't conflict.
        return await _dbContext.Xs.AnyAsync(x => x.Id == id);
    }

    public async Task<X> UpdateAsync(int id, X updatedX)
    {
        updatedX.Id = id;
        _dbContext.Xs.Update(updatedX);
        await _dbContext.SaveChangesAsync();
        return updatedX;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        X existingX = await _dbContext.Xs.FindAsync(id);
        if (existingX == null) return false;

        _dbContext.Xs.Remove(existingX);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
```

## 3. Service — `Services/IXService.cs` + `Services/XService.cs`

The service holds business rules. Expected failures return `null` or `false`, and the controller turns them into a status (rule.md §4). To let PUT tell "missing" (404) apart from "invalid" (400), the service exposes `ExistsAsync(id)` and the controller calls it before updating.

**Don't use `GetByIdAsync` for that check.** `FindAsync` tracks the entity it loads, and `Update` with a new instance of the same key then throws "another instance with the same key value is already being tracked", which becomes a 500. This was verified on this project.

```csharp
public async Task<X> AddAsync(X newX)
{
    if (!IsValid(newX)) return null;
    return await _repository.AddAsync(newX);
}
```

## 4. DTO — `DTO/XDTO.cs`

Positional `record`s in `namespace DTO`. Split them when input and output differ:

```csharp
public record XDTORequest([Required] string Name, int CategoryId, decimal Price);   // no Id: PUT takes it from the route
public record XDTOResponse(int Id, string Name, string CategoryName, decimal Price); // navigation data flattened
```

- A response never exposes secrets (`User.Password`) or whole navigation entities. Flatten them (`CategoryName`), or nest a response record (`ICollection<OrderItemDTOResponse>`).
- Data annotations (`[Required]`, `[EmailAddress]`) are validated automatically by `[ApiController]`, which returns 400.

## 5. AutoMapper — `Services/Mapper.cs`

```csharp
CreateMap<XDTORequest, X>();
CreateMap<X, XDTOResponse>()
    .ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName));
```

Why `ForCtorParam`: response DTOs are positional records, so AutoMapper fills them **through the constructor**. A constructor parameter whose name doesn't match a source property, or a flattened path like `CategoryName` -> `Category.CategoryName`, must be mapped explicitly, or mapping throws at runtime.
- Record -> entity, when names differ: `.ForMember(dest => dest.ImageName, opt => opt.MapFrom(src => src.Image))`.
- A nested collection needs a map for its item type too (e.g. `CreateMap<OrderItemDTORequest, OrderItem>()`).
- `double` <-> `decimal` converts automatically.

## 6. Controller — `webAPI/Controllers/XsController.cs`

Routes and status codes follow the table in rule.md §1.

```csharp
[Route("api/[controller]")]
[ApiController]
public class XsController : ControllerBase
{
    private readonly IXService _xService;
    private readonly IMapper _mapper;

    public XsController(IXService xService, IMapper mapper)
    {
        _xService = xService;
        _mapper = mapper;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<XDTOResponse>> GetById(int id)
    {
        X existingX = await _xService.GetByIdAsync(id);
        if (existingX == null) return NotFound();

        return Ok(_mapper.Map<XDTOResponse>(existingX));
    }

    [HttpPost]
    public async Task<ActionResult<XDTOResponse>> Create([FromBody] XDTORequest request)
    {
        X createdX = await _xService.AddAsync(_mapper.Map<X>(request));
        if (createdX == null) return BadRequest();

        XDTOResponse response = _mapper.Map<XDTOResponse>(createdX);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<XDTOResponse>> Update(int id, [FromBody] XDTORequest request)
    {
        if (!await _xService.ExistsAsync(id)) return NotFound();

        X updatedX = await _xService.UpdateAsync(id, _mapper.Map<X>(request));
        if (updatedX == null) return BadRequest();

        return Ok(_mapper.Map<XDTOResponse>(updatedX));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isDeleted = await _xService.DeleteAsync(id);
        if (!isDeleted) return NotFound();

        return NoContent();
    }
}
```

- `nameof(GetById)` needs a GET-by-id action that really returns the resource. If the controller only has the template `string Get(int id)` stub, implement it too, or the `Location` header points nowhere useful.
- In an existing controller, if an old action is already named `Get(int id)`, keep its name and use `nameof(Get)`. Don't rename existing public actions.

## 7. DI — `webAPI/Program.cs`

Registration is manual. For a **new** repository or service, add it next to the existing lines:

```csharp
builder.Services.AddTransient<IXRepository, XRepository>();
builder.Services.AddTransient<IXService, XService>();
```

If you forget this, the code still compiles but fails on the first request ("Unable to resolve service"). AutoMapper is registered by assembly scan, so new maps need nothing extra.

## 8. Verify

```powershell
dotnet build webAPI.slnx
```

Fix every error and new warning your change caused. Add a sample request to `webAPI/webAPI.http`:

```http
POST {{webAPI_HostAddress}}/api/Xs
Content-Type: application/json

{ "name": "...", "categoryId": 1, "price": 10 }

###
```

Then check your diff against rule.md: names, status codes, no template comments, no commented-out code, no unused `using`s.

## Repo-specific pitfalls

- **Names follow the DB schema**: entity, property and DTO names match table and column names. To rename, rename in the database and the code together.
- **Entities are scaffolded** (`// <auto-generated>`, EF Core Power Tools). Don't edit `Entities/*.cs` to make an endpoint work. Shape the DTO and the mapper instead.

## When done

Tell the user briefly: which files changed (one line each), the routes added (`POST api/Xs`, ...), the build result, and any rule.md violations you noticed in existing code but didn't fix.
