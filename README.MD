A Arquitetura limpa parte do principio de separar a aplicação (Problemas) em camadas, aplicando a estrategia de dividir pra conquistar. No DotNet pode-se entender camadas como projetos.  

### comandos para criar as camadas no dotnet 


- dotnet new classlib -o CleanStore.Domain

domain é onde fica as regras de negocio

- dotnet new classlib -o CleanStore.Application

é onde fica a parte de orquestração das classes, inputs de dados, orquestração do que vai acontecer. 
A Camada de aplicação é muito famosa pelos uses cases, casos de uso, que pode-se dizer que são as ações, por exemplo, cadastrar um usuário, identificar um usuário, trocar um e-mail. 

- dotnet new classlib -o CleanStore.Infrastructure

parte onde fica o banco de dados, ou serviços externos, qualquer coisa externa da nossa aplicação, ela vai ser a porta de entrada 

- dotnet new classlib -o CleanStore.Api

A interface de comunuicação entre sistemas

- dotnet sln add CleanStore.Api
- dotnet sln add CleanStore.Infrastructure
- dotnet sln add CleanStore.Application
- dotnet sln add CleanStore.Domain

adicionar projetos a soluções 

O projeto/camada de domain não esta diretamente relacionado ao DDD ou CQRS, se for de interesse usar, eles ficariam aqui mas necessáriamente seria obrigatório usar. 
E o projeto domain/camada domain é onde está o core da aplicação, as regras de negocio. 

A camada de infrastruture e responsável por suportar a aplicação

A camada de aplication é responsável por orquestrar as requisições 

PERGUNTA IMPORTANTE, DE ENTREVISTA
Por que manter as camadas/projetos separados, Application, Domain e Infrastructure, e deixar isso tudo dentra do projeto de API? 
Se voce só tem um projeto de API na final, tanto faz você ter essa separação por projetos ou não, ele só facilitaria na questão dos testes. 
Isso só é de extrema importancia se vc tivesse outras projetos q fossem fazer uso dessas camadas. por exemplo, se tivesse: 
- CleanStore.Api
- CleanStore.Infrastructure
- CleanStore.Application
- CleanStore.Domain
- CleanStore.Pwa

ai nesse caso eu conseguiria reutilizar essas camadas acima pra CleanStore.Infrastructure, CleanStore.Application, CleanStore.Domain nos projetos de CleanStore.Api e CleanStore.Pwa


