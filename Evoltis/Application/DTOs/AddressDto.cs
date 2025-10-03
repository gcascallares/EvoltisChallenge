namespace Application.DTOs
{
    public class AddressDto
    {
        //public int Id { get; set; }
        /// <summary>
        /// Street name of the user's address.
        /// </summary>
        public string Street { get; set; }
        /// <summary>
        ///House number of the user's address.
        /// </summary>
        public int Number { get; set; }
        /// <summary>
        /// City of the user's address.
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// State or province of the user's address.
        /// </summary>
        public string State { get; set; }
    }
}
