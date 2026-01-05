using System.Collections.Generic;

namespace Repositories.Contracts
{
    public class BaseResponse<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public int recordsTotal { get; set; } = 0;
    }

    public class JsonResponse
    {
        public string type { get; set; }
        public string message { get; set; }
        public object data { get; set; }
        public int recordsTotal { get; set; }
        public int recordsFiltered { get; set; }
        public int draw { get; set; }
        public string error { get; set; }
        public string icon { get; set; }
    }

    public class Response
    {
        public string code { get; set; }
        public string message { get; set; }
        public object result { get; set; }
        public int recordsTotal { get; set; }
        public string icon { get; set; }

    }

    public static class ResponseCode
    {
        public enum BaseCode
        {
            Success = 0,
            SystemError = 1,
            NotFound = 2,
            Invalid = 3,
            UnAuthorized = 4
        }

        //Reponse code tu api tra ve
        public const string SUCCESS = "0000";//Thành Công
        public const string ERROR = "0001";//Thành Công

        public const string SYSTEM_ERROR = "0002";//Lỗi hệ thống
        public const string Connect_ERROR = "0003";//Lỗi kết nối
        public const string LOGIN_ERROR = "0004";//Tài khoản hoặc mật khẩu không chính xác
        public const string UNKNOWN_ERROR = "0999";//Lỗi không xác định
        public const string UPDATE_ERROR = "0666";//Cập nhật không thành công
        public const string DATA_NOTDELETE = "0667";//Dữ liệu không thể xóa
        public const string INPUTDATA_ERROR = "0668";//Dữ liệu đầu vào không chính xác
        public const string OLDPASSWORD_ERROR = "0669";//Mật khẩu cũ không chính xác
        public const string USER_DELETED = "0700";//Tài khoản đã bị xóa
        public const string LISTMODEL_NULL = "0701";//Danh sách rỗng
        public const string DATA_NULL = "0702";//Không có dữ liệu
        public const string DATA_DUPLICATE = "0703";//Trùng lặp dữ liệu
        public const string ENOUGH_QUANTITY = "0704";//Đủ số lượng
        public const string GETTOKEN_FALSE = "0705";//Xác thực tài khoản thất bại

    }

    public static class ResponseDetail
    {
        //Reponse noi dung tu api tra ve
        public const string SUCCESSDETAIL = "成功。"; // Thành công
        public const string ERRORDETAIL = "失敗。"; // Thất bại

        public const string SYSTEM_ERRORDETAIL = "システムエラー。"; //Lỗi hệ thống
        public const string CONNECT_ERRORDETAIL = "接続エラー。"; //Lỗi kết nối;
        public const string LOGIN_ERRORDETAIL = "Tài khoản hoặc mật khẩu không chính xác";
        public const string UNKNOWN_ERRORDETAIL = "不明なエラーが発生しました。"; // Lỗi không xác định
        public const string DATA_NULLDETAIL = "データがありません。"; //Không có dữ liệu
        public const string FORGOTPASSWORD_SUSCESSDETAIL = "パスワード再設定の手順を記載したメールをお客様のメールアドレス宛てに送信しました。メールをご確認ください。メールに記載されたリンクをクリックするとパスワードをリセットできます。\r\n\r\nメールが届かない場合、迷惑メールやスパムフォルダーなどもご確認ください。";
        public const string FORGOTPASSWORD_ERRORDETAIL = "アクティベーション・キーが正しくないか、有効な時間を過ぎています。メールの内容をもう一度ご確認ください。";
        public const string ADDUSER_SUCCESSDETAIL = "ユーザーを新規登録しました。"; // Thêm người dùng thành công
        public const string ADDUSER_ERRORDETAIL = "ユーザーを新規登録できませんでした。"; // Thêm người dùng thất bại
        public const string RESETPASSWORD_SUCCESSDETAIL = "パスワードを変更しました。"; // Reset mật khẩu thành công
        public const string RESETPASSWORD_ERRORDETAIL = "パスワードの設定に失敗しました。後で再試行してください。"; // Reset mật khẩu thất bại
        public const string RESETPASSWORD_NOTIDETAIL = "メールアドに送信しました。ご確認お願い致します。"; // Một mật khẩu mới đã được gửi đến email của bạn.
        public const string CHANGEMAIL_NOTIDETAIL = "確認メールを {0} へ送りました。処理を完了させるため、内容を確認してください。"; // Một email xác nhận đã được gửi đến mail mới. Vui lòng kiểm tra nội dung để hoàn tất quy trình.
        public const string VALUENULL_ERRORDETAIL = "メールアドレス または ログイン名は必須フィールドです"; // Email hoặc tên là trường bắt buộc.


        #region "Dictionnary ResponseDetail"
        public static readonly IReadOnlyDictionary<string, string> dicResponseDetail = new Dictionary<string, string>
        {
            {"PasswordMismatch", "現在のパスワードが正しくありません。" }, //Mật khẩu hiện tại không chính xác.
            {"PasswordNewMismatch", "確認用パスワードが新しいパスワードと同じではありません" }, //Mật khẩu hiện tại không khớp.
            {"InvalidToken", "無効なトークン。"}, //Mã thông báo không hợp lệ.
            {"PasswordNull", "新しいパスワードは必須フィールドです"}, //Mật khẩu mới không được trống.
            {"PasswordConfirmNull", "確認用パスワードは必須フィールドです"}, //Mật khẩu mới không được trống.
            {"PasswordTooShort", "新しいパスワードが短すぎます。"}, //Mật khẩu mới quá ngắn.
            {"PasswordRequiresNonAlphanumeric", "新しいパスワードには、英数字以外の文字が少なくとも 1 つ含まれている必要があります。"}, //Mật khẩu mới phải chứa ít nhất một ký tự không chữ và không số.
            {"PasswordRequiresDigit", "新しいパスワードには少なくとも 1 つの数字が含まれている必要があります。"}, //Mật khẩu mới phải chứa ít nhất một chữ số.
            {"PasswordRequiresLower", "新しいパスワードには、少なくとも 1 つの小文字が含まれている必要があります。"}, //Mật khẩu mới phải chứa ít nhất một chữ cái viết thường.
            {"PasswordRequiresUpper", "新しいパスワードには、少なくとも 1 つの大文字が含まれている必要があります。"}, //Mật khẩu mới phải chứa ít nhất một chữ cái viết hoa.
            {"PasswordRequiresUniqueChars ", "新しいパスワードには、少なくとも 1 つの一意の文字が含まれている必要があります。"}, //Mật khẩu mới phải chứa ít nhất một ký tự duy nhất không trùng lặp.
            {"UserNotFound", "ユーザーは存在しません。"}, //Người dùng không tồn tại.
            {"EmailNotConfirmed", "メールが確認されていません。"}, // Email chưa được xác nhận.
            {"EmailAlreadyTaken", "このメールアドレスは既に使用されています。"}, // Địa chỉ email đã được sử dụng trước đó.
            {"EmailChangeFailed", "メールアドレスの変更に失敗しました。"}, // Thay đổi địa chỉ email thất bại.
            {"DuplicateEmail", "このメールアドレスは既に登録されています。"}, // Địa chỉ email đã tồn tại trong hệ thống.
            {"EmailNotFound", "システムデータにメールアドレスが存在しません。"}, // Địa chỉ email không có trong dữ liệu hệ thống.
            {"ValueNotFound", "ユーザー名、メールアドレスが登録されていません"}, // Địa chỉ email hoặc user không có trong dữ liệu hệ thống.
            {"InvalidEmail", "無効なメールアドレスです。"}, // Địa chỉ email không hợp lệ.
            {"EmailChangeRateLimitExceeded", "メールアドレスの変更リミットを超えました。"}, // Đã vượt quá giới hạn thay đổi địa chỉ email.
            {"EmailSubmitLimitExceeded", "パスワード変更の送信制限を超えました。"}, // Bạn đã vượt quá giới hạn gửi thay đổi mật khẩu của mình.
            {"TokenProcessed", "このトークンは以前に処理されました。"}, // Mã thông báo này đã được xử lý trước đó.
            {"TokenExpired", "このトークンの有効期限が切れています。"}, // Mã thông báo này đã hết hạn
            { "DefaultError", "デフォルトのエラー" }, // Lỗi mặc định
            { "DuplicateUserName", "ユーザー名が既に存在しています" }, // Tên người dùng đã tồn tại
            { "InvalidUserName", "無効なユーザー名です" }, // Tên người dùng không hợp lệ
            { "UserAlreadyHasPassword", "ユーザーは既にパスワードを持っています" }, // Người dùng đã có mật khẩu
            { "UserAlreadyInRole", "ユーザーは既に役割に所属しています" }, // Người dùng đã có vai trò được chỉ định
            { "UserLockoutNotEnabled", "ユーザーロックアウトが有効にされていません" }, // Chức năng khóa người dùng không được bật
            { "ArgumentNullException", "引数がnullであってはいけません" }, // Tham số không được phép là null
            { "InvalidOperationException", "無効な操作です" }, // Thao tác không hợp lệ
            { "DbUpdateException", "データベースの更新エラーが発生しました" }, // Lỗi cập nhật cơ sở dữ liệu
            { "IdentityException", "ユーザー認証エラーが発生しました" } // Lỗi xác thực người dùng
        };
        #endregion  
    }
}