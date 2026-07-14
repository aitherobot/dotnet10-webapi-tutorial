using Microsoft.AspNetCore.Http.HttpResults;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public class VideoGameCharacterService : IVideoGameCharacterService
{
    private static List<Character> _characters = new ()
    {
        new Character { Id = 1, Name = "Mario", Game = "Super Mario Bros.", Role = "Plumber" },
        new Character { Id = 2, Name = "Link", Game = "The Legend of Zelda", Role = "Hero" },
        new Character { Id = 3, Name = "Master Chief", Game = "Halo", Role = "Spartan" },
        new Character { Id = 4, Name = "Lara Croft", Game = "Tomb Raider", Role = "Archaeologist" },
        new Character { Id = 5, Name = "Kratos", Game = "God of War", Role = "God Slayer" },
    };
    
    public async Task<List<Character>> GetAllCharactersAsync()
        => await Task.FromResult(_characters);

    public async Task<Character?> GetCharacterByIdAsync(int id)
    {
        var result = _characters.FirstOrDefault(c => c.Id == id);
        return await Task.FromResult(result);
    }
    
    public Task<Character> AddCharacterAsync(Character character)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateCharacterAsync(int id, Character character)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteCharacterAsync(int id)
    {
        throw new NotImplementedException();
    }
}