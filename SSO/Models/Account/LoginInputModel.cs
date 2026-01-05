// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using System.ComponentModel.DataAnnotations;

namespace SSO.Models
{
    public class LoginInputModel
    {
        [Required(ErrorMessage = "ユーザー名 or メールアドレスは必須フィールドです。")]
        public string Username { get; set; }
        [Required(ErrorMessage = "パスワード は必須フィールドです。")]
        public string Password { get; set; }
        public bool RememberLogin { get; set; }
        public string ReturnUrl { get; set; }
    }
}