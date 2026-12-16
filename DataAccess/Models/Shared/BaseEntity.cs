namespace DataAccess.Models.Shared
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; }
        //Nullable To Give It Default Value 
        //The Date Of Craeting The Record 
        public DateTime? CreatedOn { get; set; }
        public int ModifiedBy { get; set; }
        //Nullable To Give It Default Value 
        //The Date Of Modifing The Record 
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } //For Soft Delete
    }
}
