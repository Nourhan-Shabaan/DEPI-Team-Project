using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.DTOS.ProductDtos
{
    public class UpdateProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Serial number is required")]
        [StringLength(100)]
        public string SerialNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Purchase date is required")]
        [DataType(DataType.Date)]
        public DateTime PurchaseDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a product model")]
        public int ProductModelId { get; set; }
    }
}
