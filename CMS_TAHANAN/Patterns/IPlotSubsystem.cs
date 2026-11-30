using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_TAHANAN.Patterns
{
	public interface IPlotSubsystem
	{
		DataTable GetAllPlots();
		void ReservePlot(int plotId, string applicantName, string phone, int holdingDays, decimal deposit, int userId);
	}
}
