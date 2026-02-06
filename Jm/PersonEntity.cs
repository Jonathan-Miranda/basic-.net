namespace Jm
{
    public class PersonEntity
    {
        //atributos 
        // id *aqui solo vamos a poder asignar el valor desde los metodos o el connstructor
        public Guid Id { get; private set; }
        //codigo por defecto va a ser vacio
        public string Code { get; private set; } = string.Empty;
        //nombre
        public string FirstName { get; private set; } = string.Empty;
        // apellido
        public string LastName { get; private set; } = string.Empty;
        // correo
        public string Email { get; private set; } = string.Empty;
        // telefono
        public string PhoneNumber { get; private set; } = string.Empty;
    }
}
