using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace quanlisanpham.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        private readonly string _role;

        public AuthFilter(string role = "")
        {
            _role = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            var tenDangNhap = session.GetString("TenDangNhap");

            // Chưa đăng nhập → về trang Login
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            // Kiểm tra vai trò nếu có yêu cầu
            if (!string.IsNullOrEmpty(_role))
            {
                var vaiTro = session.GetString("VaiTro");
                if (vaiTro != _role)
                {
                    context.Result = new ContentResult
                    {
                        Content = "<h2>403 - Bạn không có quyền truy cập trang này.</h2>",
                        ContentType = "text/html",
                        StatusCode = 403
                    };
                }
            }
        }
    }
}