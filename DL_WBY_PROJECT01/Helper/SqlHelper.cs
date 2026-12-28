using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_WBY_PROJECT01.Helper
{
    internal class SqlHelper
    {
        private SqlHelper() { }
        private static SqlSugarClient instance;
        private static object obj = new object();
        public static SqlSugarClient GetInstance()
        {
            lock (obj) {
                if (instance == null)
                {
                    instance = new SqlSugarClient(new ConnectionConfig()
                    {
                        //ConnectionString = "Data Source=服务器地址;Initial Catalog=数据库名;User ID=账号;Password=密码;TrustServerCertificate=True;",
                        ConnectionString = "Data Source=127.0.0.1;Initial Catalog=zmotion;User ID=sa;Password=123456;TrustServerCertificate=True;",
                        DbType = DbType.SqlServer,
                        IsAutoCloseConnection = true
                    },
         db =>
         {

             db.Aop.OnLogExecuting = (sql, pars) =>
             {

                 //获取原生SQL推荐 5.1.4.63  性能OK
                 Console.WriteLine(UtilMethods.GetNativeSql(sql, pars));

                 //获取无参数化SQL 对性能有影响，特别大的SQL参数多的，调试使用
                 //Console.WriteLine(UtilMethods.GetSqlString(DbType.SqlServer,sql,pars))


             };

             //注意多租户 有几个设置几个
             //db.GetConnection(i).Aop


         });

                }
            }
            return instance;
        }
    }
}
