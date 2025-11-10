using System;
using System.Web.Mvc;
using System.Web;
using System.Net; // Cần cho HttpStatusCode

public class ThrottleAttribute : ActionFilterAttribute
{
    public string Name { get; set; }
    public int Seconds { get; set; } // Giới hạn thời gian (giây)
    public int Requests { get; set; } // Giới hạn số lần truy cập

    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        // Sử dụng IP của người dùng làm key
        var key = string.Format("{0}-{1}", Name, filterContext.HttpContext.Request.UserHostAddress);

        // Sử dụng Cache để lưu trữ số lần truy cập
        var allowRequest = true;

        if (HttpRuntime.Cache[key] == null)
        {
            // Lần truy cập đầu tiên: Đặt giá trị là 1 và hết hạn sau 'Seconds' giây
            HttpRuntime.Cache.Add(
                key,
                1,
                null,
                DateTime.Now.AddSeconds(Seconds),
                System.Web.Caching.Cache.NoSlidingExpiration,
                System.Web.Caching.CacheItemPriority.Low,
                null
            );
        }
        else
        {
            // Lần truy cập tiếp theo: Tăng bộ đếm
            int requests = (int)HttpRuntime.Cache[key];
            if (requests >= Requests)
            {
                allowRequest = false; // Chặn nếu vượt quá giới hạn
            }
            else
            {
                HttpRuntime.Cache[key] = requests + 1; // Tăng bộ đếm
            }
        }

        if (!allowRequest)
        {
            // Trả về mã lỗi 429 Too Many Requests
            filterContext.Result = new HttpStatusCodeResult(429, "Too Many Requests");
            filterContext.HttpContext.Response.Headers.Add("Retry-After", Seconds.ToString());
        }
    }
}