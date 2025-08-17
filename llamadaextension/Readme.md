## Prueba

"{\n\"inter\": \"7500500\",\n\"extension\": \"200\"\n}"

# Comando para crear funcion
dotnet new lambda.SNS --name nameLambda

# Comando para subir funcion a aws
dotnet lambda deploy-function nombreLambda

# Crear rol y agregar permisos AWSLambda_FullAccess

# Para obtener un perfil de publicacion debes ir a AIM en aws y crear un perfil de publicacion

# Configurar aws en escritorio para subir al dash de aws
aws configure