# Tabela tras aplikacji

| Adres | Kontroler.Akcja | Metoda HTTP |
| --- | --- | --- |
| `/` | Home.Index | ANY |
| `/Home/Index` | Home.Index | ANY |
| `/Home/Privacy` | Home.Privacy | ANY |
| `/docs/{*path}` | Home.Docs | ANY |
| `/Home/Routes` | Home.Routes | ANY |
| `/Home/HttpStatus` | Home.HttpStatus | ANY |
| `/Home/Error` | Home.Error | ANY |
| `/Book/Hello` | Book.Hello | ANY |
| `/Book/Status` | Book.Status | ANY |
| `/Book/Echo` | Book.Echo | ANY |
| `/Book/Square/{id?}` | Book.Square | ANY |
| `/Book/Import` | Book.Import | POST |
| `/Book/Inspect` | Book.Inspect | ANY |
| `/Book/Sum` | Book.Sum | ANY |
| `/Book/UserAgent` | Book.UserAgent | ANY |
| `/Book/Health` | Book.Health | ANY |
| `/Book/Index` | Book.Index | ANY |
| `/Book/Details/{id:int}` | Book.Details | GET |
| `/Book/Create` | Book.Create | GET |
| `/Book/Create` | Book.Create | POST |
| `/Book/Edit/{id?}` | Book.Edit | GET / POST |
| `/Book/Delete/{id?}` | Book.Delete | GET / POST |
| `/books/year/{year:int:min(1450)}` | Book.ByYear | ANY |
| `/books/isbn/{isbn:regex(^\d{13}$)}` | Book.ByIsbn | ANY |
| `/archive/{year:int}/{month:int:range(1,12)}` | Book.Archive | ANY |
| `/Book/Boom` | Book.Boom | ANY |
| `/Admin` | Admin.Dashboard.Index | ANY |
| `/Admin/Dashboard/Index` | Admin.Dashboard.Index | ANY |
| `/Admin/Authors/Index` | Admin.Authors.Index | ANY |
| `/Admin/Authors/Create` | Admin.Authors.Create | GET / POST |
| `/Admin/Dashboard/MergePublishers` | Admin.Dashboard.MergePublishers | POST |
| `/Gravity` | Gravity.Books.Index | GET |
| `/Gravity/Books/{action=Index}/{id?}` | Gravity.Books.* | GET / POST |
| `/Gravity/Books/RemoveAuthor` | Gravity.Books.RemoveAuthor | POST |
| `/Gravity/Authors/{action=Index}/{id?}` | Gravity.Authors.* | GET / POST |
| `/Gravity/Publishers/{action=Index}/{id?}` | Gravity.Publishers.* | GET / POST |
| `/Gravity/BookLanguages/{action=Index}/{id?}` | Gravity.BookLanguages.* | GET / POST |
| `/Gravity/Reports` | Gravity.Reports.Index | GET |
