using System.ComponentModel.DataAnnotations;
namespace RepairRequestApp.Models
{
    public class RepairRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя  Обязательно")]
        [StringLength(50, MinimumLength =2, ErrorMessage="Имя должно быть от 2 до 50 символов")]
        public string Name { get; set; }

        [Required(ErrorMessage="Номер телефона обязателен")]
        [Phone(ErrorMessage ="Некорректный нмоер телефона")]
        [StringLength(15,ErrorMessage="Номер не может быть длинее 15 символов")]
        public string Phone {  get; set; }

        [Required(ErrorMessage ="Тип девайса обязателен")]
        [StringLength(30, MinimumLength =5, ErrorMessage ="В поле должно быть минимум 5 букв до 30")]
        public string Type { get; set; }

        [Required(ErrorMessage ="Это поле не может быть пустым")]
        [StringLength(200,MinimumLength =10,ErrorMessage ="Это поле должно быит от 10 до 200 символов")]
        public string ProblemDescription {  get; set; }
    }
}
