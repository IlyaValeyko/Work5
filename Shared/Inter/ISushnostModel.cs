using System.Collections.Generic;
using Shared.DTO;

namespace Shared.Interfaces
{
    public interface ISushnostModel
    {
        List<SushnostWPFDTO> GetAll();
        void Add(string name);
        bool Delete(int id);
        bool Edit(int id, string newName);
        bool Rift();
        bool Stabilize();
        double GetStability();
    }
}