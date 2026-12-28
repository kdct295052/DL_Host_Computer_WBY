using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SqlSugar;

namespace DL_WBY_PROJECT01.Entity
{
    [SugarTable("LimitGomeConfig")]

    public class LimitGomeConfig
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }

        [SugarColumn(ColumnName = "axisNum", IsNullable = true)]
        public int? AxisNum { get; set; }

        [SugarColumn(ColumnName = "pulseNum", IsNullable = true)]
        public int? PulseNum { get; set; }

        [SugarColumn(ColumnName = "forwardLimitIo", IsNullable = true)]
        public int? ForwardLimitIo { get; set; }

        [SugarColumn(ColumnName = "negativeLimitIo", IsNullable = true)]
        public int? NegativeLimitIo { get; set; }

        [SugarColumn(ColumnName = "homeIo", IsNullable = true)]
        public int? HomeIo { get; set; }

        [SugarColumn(ColumnName = "axisType", IsNullable = true)]
        public int? AxisType { get; set; }

        [SugarColumn(ColumnName = "forwardReversed", IsNullable = true)]
        public bool  ForwardReversed { get; set; }

        [SugarColumn(ColumnName = "negativeReversed", IsNullable = true)]
        public bool  NegativeReversed { get; set; }

        [SugarColumn(ColumnName = "homeReversed", IsNullable = true)]
        public bool  HomeReversed { get; set; }
        [SugarColumn(ColumnName = "card", IsNullable = true)]
        public string card { get; set; }
    }
}

