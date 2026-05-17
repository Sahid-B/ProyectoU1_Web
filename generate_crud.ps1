$entities = @(
    @{ Name="Category"; Plural="Categories"; Pk="CategoryId" },
    @{ Name="Customer"; Plural="Customers"; Pk="CustomerId" },
    @{ Name="Inventory"; Plural="Inventories"; Pk="InventoryId" },
    @{ Name="Rental"; Plural="Rentals"; Pk="RentalId" },
    @{ Name="Store"; Plural="Stores"; Pk="StoreId" }
)

$basePath = "C:\Users\Usuario\source\repos\SakilaApp\SakilaApp"

foreach ($entity in $entities) {
    $name = $entity.Name
    $plural = $entity.Plural
    $pk = $entity.Pk

    Write-Host "Procesando $plural..."

    # 1. Update Controller
    $controllerPath = "$basePath\Controllers\$($plural)Controller.cs"
    if (Test-Path $controllerPath) {
        $content = Get-Content $controllerPath -Raw
        
        $methods = @"
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] $name model)
    {
        if (ModelState.IsValid)
        {
            model.LastUpdate = DateTime.Now;
            _context.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "$name creado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.$plural.FindAsync(id.Value);
        if (model == null) return NotFound();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [FromForm] $name model)
    {
        if (id != model.$pk) return NotFound();
        if (ModelState.IsValid)
        {
            model.LastUpdate = DateTime.Now;
            _context.Update(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "$name actualizado exitosamente.";
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.$plural.FindAsync(id.Value);
        if (model == null) return NotFound();
        return View(model);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var model = await _context.$plural.FindAsync(id.Value);
        if (model == null) return NotFound();
        return View(model);
    }
}
"@

        if (-not $content.Contains("public IActionResult Create()")) {
            $content = $content.TrimEnd()
            if ($content.EndsWith("}")) {
                $content = $content.Substring(0, $content.Length - 1) + $methods
                Set-Content $controllerPath $content -Encoding UTF8
                Write-Host "Controller $plural actualizado."
            }
        }
    }

    # 2. Create Views
    $viewDir = "$basePath\Views\$plural"
    if (-not (Test-Path $viewDir)) { New-Item -ItemType Directory -Path $viewDir | Out-Null }

    $createView = @"
@model SakilaApp.Models.$name

<div class="card shadow-sm mt-4 p-4">
    <h2>Crear $name</h2>
    <hr />
    <form asp-action="Create" class="mt-4">
        @foreach (var prop in typeof(SakilaApp.Models.$name).GetProperties()) {
            if (prop.Name != "$pk" && prop.Name != "IsDeleted" && prop.Name != "LastUpdate" && (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string) || prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(DateTime))) {
                <div class="mb-3">
                    <label class="form-label">@prop.Name</label>
                    @Html.Editor(prop.Name, new { htmlAttributes = new { @class = "form-control" } })
                </div>
            }
        }
        <div class="mt-4">
            <button type="submit" class="btn btn-primary">Guardar</button>
            <a asp-action="Index" class="btn btn-secondary">Cancelar</a>
        </div>
    </form>
</div>
"@
    Set-Content "$viewDir\Create.cshtml" $createView -Encoding UTF8

    $editView = @"
@model SakilaApp.Models.$name

<div class="card shadow-sm mt-4 p-4">
    <h2>Editar $name</h2>
    <hr />
    <form asp-action="Edit" class="mt-4">
        <input type="hidden" asp-for="$pk" />
        @foreach (var prop in typeof(SakilaApp.Models.$name).GetProperties()) {
            if (prop.Name != "$pk" && prop.Name != "IsDeleted" && prop.Name != "LastUpdate" && (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string) || prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(DateTime))) {
                <div class="mb-3">
                    <label class="form-label">@prop.Name</label>
                    @Html.Editor(prop.Name, new { htmlAttributes = new { @class = "form-control" } })
                </div>
            }
        }
        <div class="mt-4">
            <button type="submit" class="btn btn-primary">Actualizar</button>
            <a asp-action="Index" class="btn btn-secondary">Cancelar</a>
        </div>
    </form>
</div>
"@
    Set-Content "$viewDir\Edit.cshtml" $editView -Encoding UTF8

    $detailsView = @"
@model SakilaApp.Models.$name

<div class="card shadow-sm mt-4 p-4">
    <h2>Detalles de $name</h2>
    <hr />
    <div class="row mt-4">
        @foreach (var prop in typeof(SakilaApp.Models.$name).GetProperties()) {
            if (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string) || prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(bool)) {
                <div class="col-md-6 mb-3">
                    <strong>@prop.Name:</strong>
                    <span>@prop.GetValue(Model)</span>
                </div>
            }
        }
    </div>
    <div class="mt-4">
        <a asp-action="Edit" asp-route-id="@Model.$pk" class="btn btn-warning">Editar</a>
        <a asp-action="Index" class="btn btn-secondary">Volver al listado</a>
    </div>
</div>
"@
    Set-Content "$viewDir\Details.cshtml" $detailsView -Encoding UTF8

    $deleteView = @"
@model SakilaApp.Models.$name

<div class="card shadow-sm mt-4 p-4 border-danger">
    <h2 class="text-danger">¿Está seguro que desea eliminar este $name?</h2>
    <hr />
    <div class="row mt-4">
        @foreach (var prop in typeof(SakilaApp.Models.$name).GetProperties()) {
            if (prop.PropertyType.IsPrimitive || prop.PropertyType == typeof(string) || prop.PropertyType == typeof(decimal) || prop.PropertyType == typeof(DateTime) || prop.PropertyType == typeof(bool)) {
                <div class="col-md-6 mb-3">
                    <strong>@prop.Name:</strong>
                    <span>@prop.GetValue(Model)</span>
                </div>
            }
        }
    </div>
    <form asp-action="Delete" class="mt-4">
        <input type="hidden" asp-for="$pk" />
        <button type="submit" class="btn btn-danger">Sí, Eliminar</button>
        <a asp-action="Index" class="btn btn-secondary">Cancelar</a>
    </form>
</div>
"@
    Set-Content "$viewDir\Delete.cshtml" $deleteView -Encoding UTF8
}

Write-Host "Generacion completada exitosamente."
