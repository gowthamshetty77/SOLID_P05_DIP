using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P05_DIP.DIP_Solution
{
    // Abstraction → High-level depends on this
    public interface INotification
    {
        void Send(string message);
    }
}
