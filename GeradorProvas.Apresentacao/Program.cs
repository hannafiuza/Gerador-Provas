using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Repositórios singleton: dados sobrevivem entre requisições, até reiniciar a API.
builder.Services.AddSingleton<IRepositorioQuestoes, RepositorioQuestoesEmMemoria>();
builder.Services.AddSingleton<IRepositorioProvas, RepositorioProvasEmMemoria>();
builder.Services.AddSingleton(Random.Shared);
// Dependências de aplicação e sorteio: uma instância por requisição.
builder.Services.AddScoped<IEmbaralhador, EmbaralhadorAleatorio>();
builder.Services.AddScoped<ServicoCadastroQuestao>();
builder.Services.AddScoped<ServicoConsultaQuestao>();
builder.Services.AddScoped<ServicoGeradorProva>();
builder.Services.AddScoped<ServicoConsultaProva>();

var app = builder.Build();
app.MapControllers();
app.Run();
