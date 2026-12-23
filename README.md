# ghlearning-quartz-dashboard-sample

[![.NET](https://github.com/gordon-hung/ghlearning-quartz-dashboard-sample/actions/workflows/dotnet.yml/badge.svg?branch=master)](https://github.com/gordon-hung/ghlearning-quartz-dashboard-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-quartz-dashboard-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-quartz-dashboard-sample/graph/badge.svg?token=OZYAualf9y)](https://codecov.io/gh/gordon-hung/ghlearning-quartz-dashboard-sample)

**English** | [繁體中文](README.zh-TW.md)

## Purpose and scope

GHLearning.QuartzDashboardSample is a .NET web application that provides a **dashboard for managing and monitoring Quartz.NET jobs**. It offers job scheduling, execution tracking and management, and follows Clean Architecture for maintainability and testability.

Job and scheduler events are captured by Quartz listeners (`QuartzJobListener`, `QuartzSchedulerListener`) and pushed to the browser in real time through a **SignalR** hub (`/schedulerHub`). Job definitions are stored in **MongoDB** through EF Core.

## System architecture

Dependencies flow inward toward the domain core. The application is split into five projects:

| Project | Layer | Responsibility |
|:--|:--|:--|
| Web | Presentation | User interface, controllers, views, SignalR hub, job handlers and listeners |
| Application | Application | Use cases, business logic orchestration, MediatR request handlers |
| Core | Domain | Business rules, domain entities, repository interfaces |
| Infrastructure | Infrastructure | Repository implementations, data access (EF Core + MongoDB), Quartz hosted service and job factory |
| SharedKernel | Cross-cutting | Common utilities and shared components |

## Tech stack

- .NET 11 / ASP.NET Core MVC + SignalR
- Quartz.NET 3.x (`Quartz`, `Quartz.AspNetCore`)
- MediatR 12, EF Core with the MongoDB provider
- OpenTelemetry (OTLP, Prometheus), health checks at `/live` and `/healthz`
- xUnit + NSubstitute

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and MongoDB (connection string in `src/GHLearning.QuartzDashboardSample.Web/appsettings.json`).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.QuartzDashboardSample.Web
```

## Summary

The project shows best practices in .NET application development:

- Clean Architecture for separation of concerns
- The mediator pattern for handling requests
- The repository pattern for data access
- Integration with modern technologies for scheduling, persistence and monitoring

## Sources

- [Quartz.NET](https://www.quartz-scheduler.net/)
- [Quartz.NET persistence and a SignalR Core dashboard (Chinese)](https://dotblogs.com.tw/nethawk/2024/10/02/quartz-net-dashboard)
- [Hosting Quartz.NET jobs in ASP.NET Core with a SignalR dashboard (Chinese)](https://dotblogs.com.tw/wasichris/2020/12/16/172524)

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
