using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities
{
    public class EmailTemplates
    {
        #region "Template qyên mật khẩu"
        public const string SubjectPasswordResetEmail = "パスワードを変更する手順。";
        public const string SubjectPasswordReset = "新しいパスワード。";
        public const string SubjectChangeEmail = "新しいメール更新。";
        public static string GeneratePasswordResetEmail(string resetLink)
        {
            return $@"
            <td align=""left"" width=""95%"" style=""font:13px/18px Arial,Helvetica,sans-serif"">
              <h2 style=""font:normal 20px/23px Arial,Helvetica,sans-serif;margin:0;padding:0 0 18px;color:black"">
              Honki会計のパスワード変更のお願い。</h2>
              ============================================= <br><br>
              ご利用のメールアドレスについて、アドレスの管理者様より変更依頼が来ました。<br>
              下記のURLにアクセスし、新しいパスワードの設定をお願いします。<br>
              <br>
              <big style=""font:16px/18px Arial,Helvetica,sans-serif""><b>
                  <a href=""{resetLink}"" style=""color:#3366cc"" target=""_blank"">
                    パスワードをリセット
                  </a>
              </b></big><br>
              <br>
              リンクが開けない場合は下記のURLをコピーし、ブラウザのアドレスバーに貼り付けますようお願いします。<br>
              <u></u><a href=""{resetLink}"" style=""color:#3366cc"" target=""_blank"">
                  {resetLink}
              </a><u></u><br>
              <br>
              <br>
              お客様ご自身で変更しない場合は、このメールを無視しても問題ありません。<br>
              本メールは送信専用のメールアドレスで送信しております。<br>
              本メールに返信いただいてもご回答いたしかねますので、あらかじめご了承ください。<br>
              <br>
              Thank you.<br>
              Honkiの会計 チーム
            </td>
        ";
        }
        public static string GeneratePasswordReset(string password)
        {
            return $@"
            <td align=""left"" width=""95%"" style=""font:13px/18px Arial,Helvetica,sans-serif"">
              <h2 style=""font:normal 20px/23px Arial,Helvetica,sans-serif;margin:0;padding:0 0 18px;color:black"">
              Honki会計のパスワード変更完了お知らせ</h2>
              ================================================== <br><br>
              パスワードリセットのリクエストを受け付けました。<br>
              アカウントの安全性を確保するために、パスワードをデフォルトにリセットしました。<br>
              <br>
              <big style=""font:16px/18px Arial,Helvetica,sans-serif""><b>
                  <a  style=""color:#3366cc"" target=""_blank"">
                     パスワード：{password}
                  </a>
              </b>
            </big>
              <br>
              <br>
              新しいパスワードはお客様のアカウントに再ログインし、すぐにパスワードをご変更ください。パスワード変更手順は、アカウント → パスワード変更の項目で変更できます。
              <br>
              <br>
              本メールは送信専用のメールアドレスで送信しております。<br>
              本メールに返信いただいてもご回答いたしかねますので、あらかじめご了承ください。<br>
              <br>
              Thank you.<br>
              Honkiの会計 チーム
            </td>
        ";
        }
        public static string GenerateChangeEmail(string resetLink, string email)
        {
            return $@"
            <td align=""left"" width=""95%"" style=""font:13px/18px Arial,Helvetica,sans-serif"">
              <h2 style=""font:normal 20px/23px Arial,Helvetica,sans-serif;margin:0;padding:0 0 18px;color:black"">
              Honki会計のメールアドレス変更完了お知らせ</h2>
              =======================================================<br><br>
              このメールは登録メールアドレスを変更された方へのメール。<br>
              {email} を新しいメールアドレスとするため、以下の「確認する」のリンクをクリックしますようお願いします。<br>
              <br>
              <big style=""font:16px/18px Arial,Helvetica,sans-serif""><b>
                  <a href=""{resetLink}"" style=""color:#3366cc"" target=""_blank"">
                    確認する
                  </a>
              </b></big><br>
              <br>
              メールアドレス: {email} <br>
              <br>
              このメールは*Honkiの会計*から発信されました。 お客様ご自身で変更しなかった場合はこのメールを受け取っても、「確認する」のリンクをクリックしないでください。<br>
              期限を過ぎると、変更画面のURLは無効となります。<br>
              <br>
              本メールは送信専用のメールアドレスで送信しております。<br>
              本メールに返信いただいてもご回答いたしかねますので、あらかじめご了承ください。<br>
              <br>
              Thank you.<br>
              Honkiの会計 チーム
            </td>
        ";
        }
        #endregion
    }
}
