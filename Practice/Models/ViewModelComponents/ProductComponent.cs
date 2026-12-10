namespace Practice.Models.ViewModelComponents
{
    public class ProductComponent
    {
        public required int ProductId { get; set; }
        public required string ProductTitle {  get; set; }
        public required string ProductFabricator {  get; set; }
        public string? ProductDescription {  get; set; }
        public string? ProductCategories {  get; set; }
        public string? ProductSubCategories {  get; set; }
        public decimal ProductCast {  get; set; }
        public int ProductStorckItemCount {  get; set; }
        public string? ProductImageRoote { get; set; }
    }
}
