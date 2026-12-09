using MascrisGymManager.Database;
using MascrisGymManager.Repository;
using MascrisGymManager.Services;
using MascrisGymManager.Screens;

// Base de datos
var database = new DatabaseConnection();

var initializer = new DatabaseInitializer(database);
initializer.Initialize();

// Repositorios
var membresiaRepository =
    new MembresiaRepository(database);

var miembroRepository =
    new MiembroRepository(database);

// Servicios
var membresiaService =
    new MembresiaService(membresiaRepository);

var miembroService =
    new MiembroService(
        miembroRepository,
        membresiaRepository);

// Pantallas
var membresiaScreen =
    new MembresiaScreen(membresiaService);

var miembroScreen =
    new MiembroScreen(
        miembroService,
        membresiaService);

// Menu principal
var mainScreen =
    new MainScreen(
        miembroScreen,
        membresiaScreen);

mainScreen.Mostrar();