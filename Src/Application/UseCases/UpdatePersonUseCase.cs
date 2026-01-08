namespace Personal.Src.Application.UseCases;

public class UpdatePersonUseCase
{
    private readonly AppDbContext context;

    public UpdatePersonUseCase(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<PersonEntity> Execute(int id, UpdatePersonDto dto)
    {
        var person = await context.Persons.FindAsync(id);

        if (person == null) throw new Exception("Person not found");

        person.Name = dto.Name ?? person.Name;
        person.Email = dto.Email ?? person.Email;

        await context.SaveChangesAsync();

        return person;
    }
}
