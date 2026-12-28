using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_WBY_PROJECT01.Entity
{
    [SugarTable("SpeedConfig")]
    public class SpeedConfigEntity
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "TextBox_lspeed", IsNullable = true)]
        public decimal? TextBox_lspeed { get; set; }

        [SugarColumn(ColumnName = "mode", IsNullable = true)]
        public string Mode { get; set; }

        [SugarColumn(ColumnName = "TextBox_speed", IsNullable = true)]
        public decimal? TextBox_speed { get; set; }

        [SugarColumn(ColumnName = "TextBox_accel", IsNullable = true)]
        public decimal? TextBox_accel { get; set; }

        [SugarColumn(ColumnName = "TextBox_decel", IsNullable = true)]
        public decimal? TextBox_decel { get; set; }

        [SugarColumn(ColumnName = "TextBox_sramp", IsNullable = true)]
        public decimal? TextBox_sramp { get; set; }

        [SugarColumn(ColumnName = "TextBox_fast", IsNullable = true)]
        public decimal? TextBox_fast { get; set; }
        public string card { get; set; }
    }
}

