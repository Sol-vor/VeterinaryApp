using Microsoft.AspNetCore.Identity;

namespace VeterinaryApp.Data.Helpers
{
        public class RuIdentityErrorDescriber : IdentityErrorDescriber
        {
            // нет цифр
            public override IdentityError PasswordRequiresDigit()
            {
                return new IdentityError
                {
                    Code = nameof(PasswordRequiresDigit),
                    Description = "Пароль должен содержать хотя бы одну цифру ('0'-'9')."
                };
            }

            // слишком короткий
            public override IdentityError PasswordTooShort(int length)
            {
                return new IdentityError
                {
                    Code = nameof(PasswordTooShort),
                    Description = $"Пароль должен содержать не менее {length} символов."
                };
            }

            //пользователь с таким логином (телефоном) уже есть
            public override IdentityError DuplicateUserName(string userName)
            => new() { Code = nameof(DuplicateUserName), Description = $"Пользователь с телефоном '{userName}' уже зарегистрирован." };

            // Ошибка по умолчанию
            public override IdentityError DefaultError()
            {
                return new IdentityError
                {
                    Code = nameof(DefaultError),
                    Description = "Произошла неизвестная ошибка."
                };
            }

}
}
