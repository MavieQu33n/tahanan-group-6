using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_TAHANAN.Patterns
{
	public interface IPaymentSubsystem
	{
		DataTable GetPaymentLedger();
		string RecordPaymentAndReceipt(int plotId, string payerName, byte methodId, string purpose, decimal amount, int userId);
	}
}
