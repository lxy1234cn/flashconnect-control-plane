using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlashConnect.Entities
{
    /// <summary>
    /// 实体基类（自增 id + 软删除标记），2026-5-19
    /// </summary>
    public class BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [MaxLength(50)]
        public string? id { get; set; }
        public bool isDelete { get; set; } = false;
    }
}
