using System.Text;
using FileCatalog.Cli;

Console.OutputEncoding = new UTF8Encoding(false);
return new CatalogApplication(Console.In, Console.Out, Console.Error).Run(args);
