namespace Personal.Src.Application.UseCases;

public class CreatePersonUseCase
{
    private readonly AppDbContext context;

    public CreatePersonUseCase(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<PersonEntity> Execute(CreatePersonDto dto)
    {
        var person = new PersonEntity
        {
            Name = dto.Name,
            Email = dto.Email
        };

        context.Persons.Add(person);
        await context.SaveChangesAsync();

        return person;
    }
}