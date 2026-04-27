using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project.Services;

public class StationService
{
    private readonly StationRepository _repo = new();

    public List<Station> GetAll() => _repo.GetAll();
    public List<Station> GetAvailable() => _repo.GetAvailable();
    public List<Station> GetByChargerType(string type) => _repo.GetByChargerType(type);
    public void Add(Station s) => _repo.Insert(s);
    public void Update(Station s) => _repo.Update(s);
    public void Delete(int stationId) => _repo.Delete(stationId);
}
