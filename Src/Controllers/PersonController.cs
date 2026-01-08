using Microsoft.AspNetCore.Mvc;
using Personal.Src.Application.UseCases;

[ApiController]
[Route("api/persons")]
public class PersonsController : ControllerBase
{
    private readonly GetPersonsUseCase getPersonsUseCase;
    private readonly CreatePersonUseCase createPersonUseCase;
    private readonly DeletePersonUseCase deletePersonUseCase;
    private readonly UpdatePersonUseCase updatePersonUseCase;

    public PersonsController(
        GetPersonsUseCase getPersonsUseCase,
        CreatePersonUseCase createPersonUseCase,
        DeletePersonUseCase deletePersonUseCase,
        UpdatePersonUseCase updatePersonUseCase
    )
    {
        this.getPersonsUseCase = getPersonsUseCase;
        this.createPersonUseCase = createPersonUseCase;
        this.deletePersonUseCase = deletePersonUseCase;
        this.updatePersonUseCase = updatePersonUseCase;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await getPersonsUseCase.Execute();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePersonDto dto)
    {
        var result = await createPersonUseCase.Execute(dto);
        return CreatedAtAction(null, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePersonDto dto)
    {
        var result = await updatePersonUseCase.Execute(id, dto);
        return Ok(result);
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await deletePersonUseCase.Execute(id);
        return NoContent();
    }
}
