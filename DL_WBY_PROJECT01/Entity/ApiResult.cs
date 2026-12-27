using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DL_WBY_PROJECT01.Entity
{
    public class ApiResult<T>
    {
        public bool isSuccess { get; set; }
        public string message { get; set; }
        public T data { get; set; }
        public static ApiResult<T> Success(T data) { 
        return new ApiResult<T> { isSuccess = true, message = "操作成功", data = data };

        }
        public static ApiResult<T> Success()
        {
            return new ApiResult<T> { isSuccess = true, message = "操作成功" };

        }
        public static ApiResult<T> Fail(string message) {
            return new ApiResult<T> { isSuccess = false, message = message };
        }
        public static ApiResult<T> Fail()
        {
            return new ApiResult<T> { isSuccess = false, message = "操作失败" };
        }
    }
}
