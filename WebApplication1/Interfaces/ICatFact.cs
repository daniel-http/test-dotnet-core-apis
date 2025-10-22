using System;

namespace WebApplication1.Interfaces;

public interface ICatFact
{
    public Task<string[]> GetRandomFact();
}
