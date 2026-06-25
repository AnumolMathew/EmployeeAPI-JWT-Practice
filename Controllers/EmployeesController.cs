using System;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public EmployeesController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var employees = await _dbContext.Employees
            .FromSqlRaw("EXEC GetEmployees")
            .ToListAsync();

        return Ok(employees);
    }

    
    [HttpGet("{id")]
    public async Task<IActionResult> GetById(int id)
    {
        var employees = await _dbContext.Employees
            .FromSqlRaw("EXEC GetEmployeeById @p0", id)
            .FirstOrDefaultAsync();
        if (employees == null)
            return NotFound();

        return Ok(employees);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync(Employee emp)
    {
        await _dbContext.Employees
            .ExecuteSqlRawAsync("EXEC AddEmployee @p0,@p1,@p1,@p3",
              emp.Name,
              emp.Email,
              emp.Department,
              emp.Salary
            )

        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(Employee emp)
    {
        await _dbContext.Employees
            .ExecuteSqlRawAsync("EXEC UpdateEmployee @p0,@p1",
              emp.Name,
              emp.Salary
            )

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        //var emp = GetById(id);

        //if(emp == null)
        //    return NotFound()

        await _dbContext.Employees
            .ExecuteSqlRawAsync("EXEC DeleteEmployee @p0",
              id)

        return Ok();
    }


    //[HttpGet]
    //public async Task<IActionResult> Get()
    //{
    //    var data =
    //    await _context.Employees.ToListAsync();

    //    return Ok(data);
    //}

    //[HttpGet("{id}")]
    //public async Task<IActionResult> Get(int id)
    //{

    //    var emp = await _context.Employees.FindAsync(id);


    //    if (emp == null)
    //        return NotFound();


    //    return Ok(emp);

    //}

    //[HttpPost]
    //public async Task<IActionResult> Create(Employee emp)
    //{

    //    _context.Employees.Add(emp);

    //    await _context.SaveChangesAsync();

    //    return Ok(emp);

    //}

    //[HttpPut("{id}")]
    //public async Task<IActionResult> Update(int id, Employee emp)
    //{

    //    var existing = await _context.Employees.FindAsync(id);

    //    if (existing == null)
    //        return NotFound();


    //    existing.Name = emp.Name;
    //    existing.Email = emp.Email;
    //    existing.Salary = emp.Salary;

    //    await _context.SaveChangesAsync();

    //    return Ok(existing);
    //}

    //[HttpDelete("{id}")]
    //public async Task<IActionResult> Delete(int id)
    //{

    //    var emp = await _context.Employees.FindAsync(id);
    //    if (emp == null)
    //        return NotFound();

    //    _context.Remove(emp);
    //    await _context.SaveChangesAsync();


    //    return Ok();
    //}


    //[HttpGet("search/{dept}")]
    //public async Task<IActionResult> Search(string dept)
    //{
    //    var result = await _context.Employees
    //    .Where(x => x.Department == dept)
    //    .ToListAsync();

    //    return Ok(result);
    //}

}}
