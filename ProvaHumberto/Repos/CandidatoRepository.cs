using System.Collections.Generic;

public class CandidatoRepository : ICandidatoRepository
{
    private readonly List<Candidato> _candidatos = new();
    public void Adicionar(Candidato candidato) => _candidatos.Add(candidato);
    public IEnumerable<Candidato> Listar() => _candidatos;
    public bool ExisteNumero(int numero) => _candidatos.Any(c => c.NumeroCandidato == numero);
}