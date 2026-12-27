[1mdiff --git a/KafkaLearning.API/Middleware/GlobalExceptionMiddleware.cs b/KafkaLearning.API/Middleware/GlobalExceptionMiddleware.cs[m
[1mnew file mode 100644[m
[1mindex 0000000..b8fc4fb[m
[1m--- /dev/null[m
[1m+++ b/KafkaLearning.API/Middleware/GlobalExceptionMiddleware.cs[m
[36m@@ -0,0 +1,67 @@[m
[32m+[m[32m﻿using FluentValidation;[m
[32m+[m[32musing System.Net;[m
[32m+[m[32musing System.Text.Json;[m
[32m+[m
[32m+[m[32mnamespace KafkaLearning.API.Middleware[m
[32m+[m[32m{[m
[32m+[m[32m    public class GlobalExceptionMiddleware[m
[32m+[m[32m    {[m
[32m+[m[32m        private readonly RequestDelegate _next;[m
[32m+[m[32m        private readonly ILogger<GlobalExceptionMiddleware> _logger;[m
[32m+[m
[32m+[m[32m        public GlobalExceptionMiddleware([m
[32m+[m[32m            RequestDelegate next,[m
[32m+[m[32m            ILogger<GlobalExceptionMiddleware> logger)[m
[32m+[m[32m        {[m
[32m+[m[32m            _next = next;[m
[32m+[m[32m            _logger = logger;[m
[32m+[m[32m        }[m
[32m+[m
[32m+[m[32m        public async Task InvokeAsync(HttpContext context)[m
[32m+[m[32m        {[m
[32m+[m[32m            try[m
[32m+[m[32m            {[m
[32m+[m[32m                await _next(context);[m
[32m+[m[32m            }[m
[32m+[m[32m            catch (ValidationException ex)[m
[32m+[m[32m            {[m
[32m+[m[32m                _logger.LogWarning(ex, "Request validation failed.");[m
[32m+[m
[32m+[m[32m                context.Response.StatusCode =[m
[32m+[m[32m                    (int)HttpStatusCode.BadRequest;[m
[32m+[m
[32m+[m[32m                context.Response.ContentType = "application/json";[m
[32m+[m
[32m+[m[32m                var response = new[m
[32m+[m[32m                {[m
[32m+[m[32m                    Message = "Validation failed.",[m
[32m+[m[32m                    Errors = ex.Errors.Select(error => new[m
[32m+[m[32m                    {[m
[32m+[m[32m                        Field = error.PropertyName,[m
[32m+[m[32m                        Error = error.ErrorMessage[m
[32m+[m[32m                    })[m
[32m+[m[32m                };[m
[32m+[m
[32m+[m[32m                await context.Response.WriteAsync([m
[32m+[m[32m                    JsonSerializer.Serialize(response));[m
[32m+[m[32m            }[m
[32m+[m[32m            catch (Exception ex)[m
[32m+[m[32m            {[m
[32m+[m[32m                _logger.LogError(ex, "An unexpected error occurred.");[m
[32m+[m
[32m+[m[32m                context.Response.StatusCode =[m
[32m+[m[32m                    (int)HttpStatusCode.InternalServerError;[m
[32m+[m
[32m+[m[32m                context.Response.ContentType = "application/json";[m
[32m+[m
[32m+[m[32m                var response = new[m
[32m+[m[32m                {[m
[32m+[m[32m                    Message = "An unexpected error occurred."[m
[32m+[m[32m                };[m
[32m+[m
[32m+[m[32m                await context.Response.WriteAsync([m
[32m+[m[32m                    JsonSerializer.Serialize(response));[m
[32m+[m[32m            }[m
[32m+[m[32m        }[m
[32m+[m[32m    }[m
[32m+[m[32m}[m
\ No newline at end of file[m
