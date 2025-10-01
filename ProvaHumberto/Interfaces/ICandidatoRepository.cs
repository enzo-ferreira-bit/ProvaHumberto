public interface ICandidatoRepository
{
    void Adicionar(Candidato candidato);
    IEnumerable<Candidato> Listar();
    bool ExisteNumero(int numero);
}