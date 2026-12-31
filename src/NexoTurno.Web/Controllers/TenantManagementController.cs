using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NexoTurno.Application.Tenancy;
using NexoTurno.Domain.Entities;
using NexoTurno.Infrastructure.Persistence;
using NexoTurno.Web.Models.TenantAdmin;

namespace NexoTurno.Web.Controllers;

[Authorize(Policy = "TenantAdministrator")]
[AutoValidateAntiforgeryToken]
[Route("establecimientos/{tenantSlug}/gestion")]
public sealed class TenantManagementController(
    NexoTurnoDbContext dbContext,
    ITenantContext tenantContext) : Controller
{
    private Guid CurrentTenantId => tenantContext.TenantId
        ?? throw new InvalidOperationException("A tenant context is required for this operation.");

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["TenantSlug"] = tenantContext.TenantSlug;
        ViewData["TenantName"] = await dbContext.Tenants
            .Where(x => x.Id == CurrentTenantId)
            .Select(x => x.Name)
            .SingleAsync(HttpContext.RequestAborted);
        return View();
    }

    [HttpGet("clientes")]
    public async Task<IActionResult> Customers(string? q, int page = 1)
    {
        page = Math.Max(page, 1);
        const int pageSize = 25;
        var query = dbContext.Customers.AsNoTracking().Where(x => x.TenantId == CurrentTenantId);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim();
            query = query.Where(x => x.DisplayName.Contains(search) || (x.Email != null && x.Email.Contains(search)));
        }

        var totalCount = await query.CountAsync(HttpContext.RequestAborted);
        var lastPage = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        page = Math.Min(page, lastPage);
        ViewBag.Query = q;
        ViewBag.Page = page;
        ViewBag.TotalCount = totalCount;
        ViewBag.PageSize = pageSize;
        var customers = await query.OrderBy(x => x.DisplayName)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(HttpContext.RequestAborted);
        return View(customers);
    }

    [HttpGet("clientes/nuevo")]
    public IActionResult CreateCustomer() => View("CustomerForm", new CustomerFormViewModel());

    [HttpPost("clientes/nuevo")]
    public async Task<IActionResult> CreateCustomer(CustomerFormViewModel model)
    {
        if (!ModelState.IsValid) return View("CustomerForm", model);

        dbContext.Customers.Add(new Customer
        {
            Id = Guid.NewGuid(),
            TenantId = CurrentTenantId,
            DisplayName = model.DisplayName.Trim(),
            Email = NormalizeOptional(model.Email),
            Phone = NormalizeOptional(model.Phone)
        });
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Customers), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("clientes/{id:guid}/editar")]
    public async Task<IActionResult> EditCustomer(Guid id)
    {
        var customer = await dbContext.Customers.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (customer is null) return NotFound();
        return View("CustomerForm", new CustomerFormViewModel
        {
            Id = customer.Id,
            DisplayName = customer.DisplayName,
            Email = customer.Email,
            Phone = customer.Phone
        });
    }

    [HttpPost("clientes/{id:guid}/editar")]
    public async Task<IActionResult> EditCustomer(Guid id, CustomerFormViewModel model)
    {
        if (model.Id != id) return BadRequest();
        if (!ModelState.IsValid) return View("CustomerForm", model);

        var customer = await dbContext.Customers
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (customer is null) return NotFound();
        customer.DisplayName = model.DisplayName.Trim();
        customer.Email = NormalizeOptional(model.Email);
        customer.Phone = NormalizeOptional(model.Phone);
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Customers), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpPost("clientes/{id:guid}/eliminar")]
    public async Task<IActionResult> DeleteCustomer(Guid id)
    {
        var customer = await dbContext.Customers
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (customer is null) return NotFound();
        if (await dbContext.Bookings.AnyAsync(x => x.TenantId == CurrentTenantId && x.CustomerId == id, HttpContext.RequestAborted))
        {
            TempData["AdminMessage"] = "No se puede eliminar un cliente con reservas. Conserva su historial.";
            return RedirectToAction(nameof(Customers), new { tenantSlug = tenantContext.TenantSlug });
        }

        dbContext.Customers.Remove(customer);
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Customers), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("categorias")]
    public async Task<IActionResult> Categories() => View(await dbContext.ServiceCategories.AsNoTracking()
        .Where(x => x.TenantId == CurrentTenantId).OrderBy(x => x.Name).ToListAsync(HttpContext.RequestAborted));

    [HttpGet("categorias/nueva")]
    public IActionResult CreateCategory() => View("CategoryForm", new CategoryFormViewModel());

    [HttpPost("categorias/nueva")]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View("CategoryForm", model);
        if (await dbContext.ServiceCategories.AnyAsync(x => x.TenantId == CurrentTenantId && x.Name == model.Name.Trim(), HttpContext.RequestAborted))
        {
            ModelState.AddModelError(nameof(model.Name), "Ya existe una categoría con ese nombre.");
            return View("CategoryForm", model);
        }

        dbContext.ServiceCategories.Add(new ServiceCategory
        {
            Id = Guid.NewGuid(), TenantId = CurrentTenantId,
            Name = model.Name.Trim(), IsActive = model.IsActive
        });
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Categories), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("categorias/{id:guid}/editar")]
    public async Task<IActionResult> EditCategory(Guid id)
    {
        var category = await dbContext.ServiceCategories.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (category is null) return NotFound();
        return View("CategoryForm", new CategoryFormViewModel { Id = id, Name = category.Name, IsActive = category.IsActive });
    }

    [HttpPost("categorias/{id:guid}/editar")]
    public async Task<IActionResult> EditCategory(Guid id, CategoryFormViewModel model)
    {
        if (model.Id != id) return BadRequest();
        if (!ModelState.IsValid) return View("CategoryForm", model);
        var category = await dbContext.ServiceCategories
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (category is null) return NotFound();
        if (await dbContext.ServiceCategories.AnyAsync(x => x.TenantId == CurrentTenantId && x.Id != id && x.Name == model.Name.Trim(), HttpContext.RequestAborted))
        {
            ModelState.AddModelError(nameof(model.Name), "Ya existe una categoría con ese nombre.");
            return View("CategoryForm", model);
        }

        category.Name = model.Name.Trim();
        category.IsActive = model.IsActive;
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Categories), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpPost("categorias/{id:guid}/eliminar")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var category = await dbContext.ServiceCategories
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (category is null) return NotFound();
        if (await dbContext.Services.AnyAsync(x => x.TenantId == CurrentTenantId && x.CategoryId == id, HttpContext.RequestAborted))
        {
            TempData["AdminMessage"] = "La categoría tiene servicios asociados. Desactívala para conservar el historial.";
            return RedirectToAction(nameof(Categories), new { tenantSlug = tenantContext.TenantSlug });
        }

        dbContext.ServiceCategories.Remove(category);
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Categories), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("servicios")]
    public async Task<IActionResult> Services() => View(await dbContext.Services.AsNoTracking()
        .Where(x => x.TenantId == CurrentTenantId).Include(x => x.Category).OrderBy(x => x.Name)
        .ToListAsync(HttpContext.RequestAborted));

    [HttpGet("servicios/nuevo")]
    public async Task<IActionResult> CreateService()
    {
        await PopulateCategoriesAsync();
        return View("ServiceForm", new ServiceFormViewModel());
    }

    [HttpPost("servicios/nuevo")]
    public async Task<IActionResult> CreateService(ServiceFormViewModel model)
    {
        if (model.CategoryId.HasValue && !await CategoryExistsAsync(model.CategoryId.Value))
            ModelState.AddModelError(nameof(model.CategoryId), "Selecciona una categoría de este establecimiento.");
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View("ServiceForm", model);
        }

        dbContext.Services.Add(new Service
        {
            Id = Guid.NewGuid(), TenantId = CurrentTenantId, CategoryId = model.CategoryId,
            Name = model.Name.Trim(), Description = NormalizeOptional(model.Description),
            Price = model.Price, DurationMinutes = model.DurationMinutes, IsActive = model.IsActive
        });
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Services), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("servicios/{id:guid}/editar")]
    public async Task<IActionResult> EditService(Guid id)
    {
        var service = await dbContext.Services.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (service is null) return NotFound();
        await PopulateCategoriesAsync(service.CategoryId);
        return View("ServiceForm", new ServiceFormViewModel
        {
            Id = id, CategoryId = service.CategoryId, Name = service.Name, Description = service.Description,
            Price = service.Price, DurationMinutes = service.DurationMinutes, IsActive = service.IsActive
        });
    }

    [HttpPost("servicios/{id:guid}/editar")]
    public async Task<IActionResult> EditService(Guid id, ServiceFormViewModel model)
    {
        if (model.Id != id) return BadRequest();
        if (model.CategoryId.HasValue && !await CategoryExistsAsync(model.CategoryId.Value))
            ModelState.AddModelError(nameof(model.CategoryId), "Selecciona una categoría de este establecimiento.");
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View("ServiceForm", model);
        }

        var service = await dbContext.Services
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (service is null) return NotFound();
        service.CategoryId = model.CategoryId;
        service.Name = model.Name.Trim();
        service.Description = NormalizeOptional(model.Description);
        service.Price = model.Price;
        service.DurationMinutes = model.DurationMinutes;
        service.IsActive = model.IsActive;
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Services), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("empleados")]
    public async Task<IActionResult> Employees() => View(await dbContext.Employees.AsNoTracking()
        .Where(x => x.TenantId == CurrentTenantId).Include(x => x.EmployeeServices).ThenInclude(x => x.Service)
        .OrderBy(x => x.FullName).ToListAsync(HttpContext.RequestAborted));

    [HttpGet("empleados/nuevo")]
    public async Task<IActionResult> CreateEmployee()
    {
        await PopulateServicesAsync();
        return View("EmployeeForm", new EmployeeFormViewModel());
    }

    [HttpPost("empleados/nuevo")]
    public async Task<IActionResult> CreateEmployee(EmployeeFormViewModel model)
    {
        await ValidateEmployeeServicesAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateServicesAsync(model.ServiceIds);
            return View("EmployeeForm", model);
        }

        var employee = new Employee
        {
            Id = Guid.NewGuid(), TenantId = CurrentTenantId,
            FullName = model.FullName.Trim(), Email = NormalizeOptional(model.Email), IsActive = model.IsActive
        };
        dbContext.Employees.Add(employee);
        AddEmployeeServices(employee.Id, model.ServiceIds);
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Employees), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("empleados/{id:guid}/editar")]
    public async Task<IActionResult> EditEmployee(Guid id)
    {
        var employee = await dbContext.Employees.AsNoTracking().Include(x => x.EmployeeServices)
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (employee is null) return NotFound();
        var model = new EmployeeFormViewModel
        {
            Id = id, FullName = employee.FullName, Email = employee.Email, IsActive = employee.IsActive,
            ServiceIds = employee.EmployeeServices.Select(x => x.ServiceId).ToList()
        };
        await PopulateServicesAsync(model.ServiceIds);
        return View("EmployeeForm", model);
    }

    [HttpPost("empleados/{id:guid}/editar")]
    public async Task<IActionResult> EditEmployee(Guid id, EmployeeFormViewModel model)
    {
        if (model.Id != id) return BadRequest();
        await ValidateEmployeeServicesAsync(model);
        if (!ModelState.IsValid)
        {
            await PopulateServicesAsync(model.ServiceIds);
            return View("EmployeeForm", model);
        }

        var employee = await dbContext.Employees.Include(x => x.EmployeeServices)
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (employee is null) return NotFound();
        employee.FullName = model.FullName.Trim();
        employee.Email = NormalizeOptional(model.Email);
        employee.IsActive = model.IsActive;
        dbContext.EmployeeServices.RemoveRange(employee.EmployeeServices);
        AddEmployeeServices(employee.Id, model.ServiceIds);
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Employees), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpPost("empleados/{id:guid}/estado")]
    public async Task<IActionResult> ToggleEmployee(Guid id)
    {
        var employee = await dbContext.Employees
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (employee is null) return NotFound();
        employee.IsActive = !employee.IsActive;
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Employees), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("recursos")]
    public async Task<IActionResult> Resources() => View(await dbContext.Resources.AsNoTracking()
        .Where(x => x.TenantId == CurrentTenantId).OrderBy(x => x.Name).ToListAsync(HttpContext.RequestAborted));

    [HttpGet("recursos/nuevo")]
    public IActionResult CreateResource() => View("ResourceForm", new ResourceFormViewModel());

    [HttpPost("recursos/nuevo")]
    public async Task<IActionResult> CreateResource(ResourceFormViewModel model)
    {
        if (!ModelState.IsValid) return View("ResourceForm", model);
        dbContext.Resources.Add(new Resource
        {
            Id = Guid.NewGuid(), TenantId = CurrentTenantId, Name = model.Name.Trim(),
            Kind = model.Kind, Capacity = model.Capacity, IsActive = model.IsActive
        });
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Resources), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("recursos/{id:guid}/editar")]
    public async Task<IActionResult> EditResource(Guid id)
    {
        var resource = await dbContext.Resources.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (resource is null) return NotFound();
        return View("ResourceForm", new ResourceFormViewModel
        {
            Id = id, Name = resource.Name, Kind = resource.Kind, Capacity = resource.Capacity, IsActive = resource.IsActive
        });
    }

    [HttpPost("recursos/{id:guid}/editar")]
    public async Task<IActionResult> EditResource(Guid id, ResourceFormViewModel model)
    {
        if (model.Id != id) return BadRequest();
        if (!ModelState.IsValid) return View("ResourceForm", model);
        var resource = await dbContext.Resources
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (resource is null) return NotFound();
        resource.Name = model.Name.Trim();
        resource.Kind = model.Kind;
        resource.Capacity = model.Capacity;
        resource.IsActive = model.IsActive;
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Resources), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpPost("recursos/{id:guid}/estado")]
    public async Task<IActionResult> ToggleResource(Guid id)
    {
        var resource = await dbContext.Resources
            .SingleOrDefaultAsync(x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);
        if (resource is null) return NotFound();
        resource.IsActive = !resource.IsActive;
        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        return RedirectToAction(nameof(Resources), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("horarios")]
    public async Task<IActionResult> BusinessHours()
    {
        var records = await dbContext.TenantBusinessHours.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId).ToListAsync(HttpContext.RequestAborted);
        var days = Enum.GetValues<DayOfWeek>().Select(day =>
        {
            var record = records.SingleOrDefault(x => x.DayOfWeek == day);
            return new BusinessHourRowViewModel
            {
                DayOfWeek = day, IsClosed = record?.IsClosed ?? true,
                OpensAt = record?.OpensAt, ClosesAt = record?.ClosesAt
            };
        }).ToList();
        return View(new BusinessHoursViewModel { Days = days });
    }

    [HttpPost("horarios")]
    public async Task<IActionResult> BusinessHours(BusinessHoursViewModel model)
    {
        var validDays = Enum.GetValues<DayOfWeek>();
        if (model.Days.Count != validDays.Length || model.Days.Select(x => x.DayOfWeek).Distinct().Count() != validDays.Length ||
            model.Days.Any(x => !Enum.IsDefined(x.DayOfWeek)))
        {
            ModelState.AddModelError(string.Empty, "El formulario debe incluir una sola fila para cada día de la semana.");
        }

        foreach (var day in model.Days.Where(x => !x.IsClosed))
        {
            if (!day.OpensAt.HasValue || !day.ClosesAt.HasValue || day.OpensAt >= day.ClosesAt)
                ModelState.AddModelError(string.Empty, "En los días abiertos, la hora de apertura debe ser anterior al cierre.");
        }

        if (!ModelState.IsValid) return View(model);
        var existing = await dbContext.TenantBusinessHours
            .Where(x => x.TenantId == CurrentTenantId).ToListAsync(HttpContext.RequestAborted);
        foreach (var day in model.Days)
        {
            var record = existing.SingleOrDefault(x => x.DayOfWeek == day.DayOfWeek);
            if (record is null)
            {
                record = new TenantBusinessHour { Id = Guid.NewGuid(), TenantId = CurrentTenantId, DayOfWeek = day.DayOfWeek };
                dbContext.TenantBusinessHours.Add(record);
            }
            record.IsClosed = day.IsClosed;
            record.OpensAt = day.IsClosed ? null : day.OpensAt;
            record.ClosesAt = day.IsClosed ? null : day.ClosesAt;
        }

        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        TempData["AdminMessage"] = "Los horarios del establecimiento se guardaron.";
        return RedirectToAction(nameof(BusinessHours), new { tenantSlug = tenantContext.TenantSlug });
    }

    [HttpGet("horarios/empleados")]
    public async Task<IActionResult> EmployeeHours(Guid? employeeId)
    {
        var employees = await dbContext.Employees.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId && x.IsActive).OrderBy(x => x.FullName)
            .ToListAsync(HttpContext.RequestAborted);
        if (employeeId is null && employees.Count > 0) employeeId = employees[0].Id;
        ViewBag.Employees = new SelectList(employees, "Id", "FullName", employeeId);
        if (employeeId is null) return View(new EmployeeHoursViewModel());
        if (!employees.Any(x => x.Id == employeeId)) return NotFound();

        var records = await dbContext.EmployeeWorkingHours.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId && x.EmployeeId == employeeId)
            .ToListAsync(HttpContext.RequestAborted);
        var model = new EmployeeHoursViewModel
        {
            EmployeeId = employeeId,
            Days = Enum.GetValues<DayOfWeek>().Select(day =>
            {
                var record = records.SingleOrDefault(x => x.DayOfWeek == day);
                return new EmployeeHourRowViewModel
                {
                    DayOfWeek = day, IsWorking = record is not null,
                    StartsAt = record?.StartsAt ?? new TimeOnly(9, 0),
                    EndsAt = record?.EndsAt ?? new TimeOnly(17, 0)
                };
            }).ToList()
        };
        return View(model);
    }

    [HttpPost("horarios/empleados")]
    public async Task<IActionResult> EmployeeHours(EmployeeHoursViewModel model)
    {
        var employeeExists = model.EmployeeId.HasValue && await dbContext.Employees.AnyAsync(
            x => x.Id == model.EmployeeId && x.TenantId == CurrentTenantId && x.IsActive, HttpContext.RequestAborted);
        if (!employeeExists) ModelState.AddModelError(nameof(model.EmployeeId), "Selecciona un empleado activo de este establecimiento.");

        var validDays = Enum.GetValues<DayOfWeek>();
        if (model.Days.Count != validDays.Length || model.Days.Select(x => x.DayOfWeek).Distinct().Count() != validDays.Length ||
            model.Days.Any(x => !Enum.IsDefined(x.DayOfWeek)))
            ModelState.AddModelError(string.Empty, "El formulario debe incluir una sola fila para cada día de la semana.");
        foreach (var day in model.Days.Where(x => x.IsWorking))
        {
            if (day.StartsAt >= day.EndsAt)
                ModelState.AddModelError(string.Empty, "La hora de inicio debe ser anterior a la hora de fin.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateEmployeeChoicesAsync(model.EmployeeId);
            return View(model);
        }

        var existing = await dbContext.EmployeeWorkingHours.Where(x =>
            x.TenantId == CurrentTenantId && x.EmployeeId == model.EmployeeId).ToListAsync(HttpContext.RequestAborted);
        foreach (var day in model.Days)
        {
            var record = existing.SingleOrDefault(x => x.DayOfWeek == day.DayOfWeek);
            if (!day.IsWorking)
            {
                if (record is not null) dbContext.EmployeeWorkingHours.Remove(record);
                continue;
            }

            if (record is null)
            {
                record = new EmployeeWorkingHour
                {
                    Id = Guid.NewGuid(), TenantId = CurrentTenantId,
                    EmployeeId = model.EmployeeId!.Value, DayOfWeek = day.DayOfWeek
                };
                dbContext.EmployeeWorkingHours.Add(record);
            }
            record.StartsAt = day.StartsAt;
            record.EndsAt = day.EndsAt;
        }

        await dbContext.SaveChangesAsync(HttpContext.RequestAborted);
        TempData["AdminMessage"] = "Los horarios del empleado se guardaron.";
        return RedirectToAction(nameof(EmployeeHours), new { tenantSlug = tenantContext.TenantSlug, employeeId = model.EmployeeId });
    }

    private async Task<bool> CategoryExistsAsync(Guid id) => await dbContext.ServiceCategories.AnyAsync(
        x => x.Id == id && x.TenantId == CurrentTenantId, HttpContext.RequestAborted);

    private async Task PopulateCategoriesAsync(Guid? selected = null)
    {
        var categories = await dbContext.ServiceCategories.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId).OrderBy(x => x.Name).ToListAsync(HttpContext.RequestAborted);
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selected);
    }

    private async Task PopulateServicesAsync(IEnumerable<Guid>? selected = null)
    {
        var services = await dbContext.Services.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId && x.IsActive).OrderBy(x => x.Name).ToListAsync(HttpContext.RequestAborted);
        ViewBag.Services = new MultiSelectList(services, "Id", "Name", selected);
    }

    private async Task ValidateEmployeeServicesAsync(EmployeeFormViewModel model)
    {
        model.ServiceIds = model.ServiceIds.Distinct().ToList();
        if (model.ServiceIds.Count == 0) return;
        var count = await dbContext.Services.CountAsync(x => x.TenantId == CurrentTenantId && x.IsActive && model.ServiceIds.Contains(x.Id), HttpContext.RequestAborted);
        if (count != model.ServiceIds.Count)
            ModelState.AddModelError(nameof(model.ServiceIds), "Selecciona solo servicios activos de este establecimiento.");
    }

    private void AddEmployeeServices(Guid employeeId, IEnumerable<Guid> serviceIds)
    {
        foreach (var serviceId in serviceIds)
        {
            dbContext.EmployeeServices.Add(new EmployeeService
            {
                TenantId = CurrentTenantId, EmployeeId = employeeId, ServiceId = serviceId
            });
        }
    }

    private async Task PopulateEmployeeChoicesAsync(Guid? selected)
    {
        var employees = await dbContext.Employees.AsNoTracking()
            .Where(x => x.TenantId == CurrentTenantId && x.IsActive).OrderBy(x => x.FullName)
            .ToListAsync(HttpContext.RequestAborted);
        ViewBag.Employees = new SelectList(employees, "Id", "FullName", selected);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
