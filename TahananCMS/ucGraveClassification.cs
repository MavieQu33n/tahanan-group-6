using System;
using System.Data;
using System.Windows.Forms;

namespace TahananCMS
{
    public partial class ucGraveClassification : UserControl
    {
        public ucGraveClassification()
        {
            InitializeComponent();
            flpClassifications.WrapContents = true;
            flpClassifications.AutoScroll = true;

            btnAddClass.Click += (s, e) =>
            {
                using (frmAddClassification modal = new frmAddClassification())
                {
                    if (modal.ShowDialog() == DialogResult.OK) LoadClassifications();
                }
            };
            LoadClassifications();
        }

        public void LoadClassifications()
        {
            flpClassifications.Controls.Clear();
            DataTable dt = DbHelper.GetTable("SELECT * FROM dbo.plot_classifications ORDER BY classification_code");
            foreach (DataRow row in dt.Rows)
            {
                ucClassCard card = new ucClassCard();
                string dim = (row["width_m"] != DBNull.Value && row["length_m"] != DBNull.Value)
                    ? $"{row["width_m"]}m x {row["length_m"]}m"
                    : "Standard Dimensions";

                card.SetData(
                    row["classification_code"].ToString(),
                    row["classification_name"].ToString(),
                    row["description"].ToString(),
                    dim,
                    $"Up to {row["interment_capacity"]} vaults",
                    Convert.ToDecimal(row["standard_price"]),
                    Convert.ToBoolean(row["is_active"]) ? "ACTIVE" : "INACTIVE"
                );
                flpClassifications.Controls.Add(card);
            }
        }
    }
}
