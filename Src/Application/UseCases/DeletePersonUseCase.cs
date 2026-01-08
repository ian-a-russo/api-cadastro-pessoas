namespace Personal.Src.Application.UseCases;

public class DeletePersonUseCase
{
    private readonly AppDbContext context;

    public DeletePersonUseCase(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<PersonEntity> Execute(int id)
    {
        var person = await context.Persons.FindAsync(id);

        if (person == null)
        {
            throw new KeyNotFoundException("Person not found");
        }

        context.Persons.Remove(person);
        await context.SaveChangesAsync();

        return person;
    }
}