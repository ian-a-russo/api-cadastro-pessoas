namespace Personal.Src.Application.UseCases;

using Microsoft.EntityFrameworkCore;

public class GetPersonsUseCase
{
    private readonly AppDbContext context;

    public GetPersonsUseCase(AppDbContext context)
    {
        this.context = context;
    }

    public async Task<List<PersonEntity>> Execute()
    {
        return await context.Persons.ToListAsync();
    }

}