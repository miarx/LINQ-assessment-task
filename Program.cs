using System;
using Library;
using OnlineStore;
using University;
using Clinic;

using var library = new LibraryContext();
using var store = new StoreContext();
using var university = new UniversityContext();
using var clinic = new ClinicContext();

Console.WriteLine(
    $"Library: {library.Database.CanConnect()}");

Console.WriteLine(
    $"Online Store: {store.Database.CanConnect()}");

Console.WriteLine(
    $"University: {university.Database.CanConnect()}");

Console.WriteLine(
    $"Clinic: {clinic.Database.CanConnect()}");
