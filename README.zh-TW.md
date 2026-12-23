# ghlearning-quartz-dashboard-sample

[![.NET](https://github.com/gordon-hung/ghlearning-quartz-dashboard-sample/actions/workflows/dotnet.yml/badge.svg?branch=master)](https://github.com/gordon-hung/ghlearning-quartz-dashboard-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-quartz-dashboard-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-quartz-dashboard-sample/graph/badge.svg?token=OZYAualf9y)](https://codecov.io/gh/gordon-hung/ghlearning-quartz-dashboard-sample)

[English](README.md) | **繁體中文**

## 目的與範圍

GHLearning.QuartzDashboardSample 是一個 .NET 網頁應用程式，提供 **管理與監控 Quartz.NET 任務的儀表板**。它提供任務排程、執行追蹤與管理功能，並遵循 Clean Architecture 以提升可維護性與可測試性。

任務與排程器事件由 Quartz listener（`QuartzJobListener`、`QuartzSchedulerListener`）擷取，並透過 **SignalR** hub（`/schedulerHub`）即時推送到瀏覽器。任務定義以 EF Core 儲存於 **MongoDB**。

## 系統架構

相依方向由外向內指向領域核心。應用程式分為五個專案：

| 專案 | 層級 | 職責 |
|:--|:--|:--|
| Web | 表現層 | 使用者介面、Controller、View、SignalR hub、Job handler 與 listener |
| Application | 應用層 | 用例、業務邏輯協調、MediatR 請求處理器 |
| Core | 領域層 | 業務規則、領域實體、Repository 介面 |
| Infrastructure | 基礎設施層 | Repository 實作、資料存取（EF Core + MongoDB）、Quartz hosted service 與 job factory |
| SharedKernel | 橫切關注點 | 共用工具與元件 |

## 技術堆疊

- .NET 11 / ASP.NET Core MVC + SignalR
- Quartz.NET 3.x（`Quartz`、`Quartz.AspNetCore`）
- MediatR 12、EF Core + MongoDB provider
- OpenTelemetry（OTLP、Prometheus），健康檢查 `/live` 與 `/healthz`
- xUnit + NSubstitute

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 MongoDB（連線字串見 `src/GHLearning.QuartzDashboardSample.Web/appsettings.json`）。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.QuartzDashboardSample.Web
```

## 總結

本專案展示 .NET 應用程式開發的最佳實務：

- 以 Clean Architecture 分離關注點
- 以 Mediator 模式處理請求
- 以 Repository 模式存取資料
- 整合排程、持久化與監控等現代技術

## 參考來源

- [Quartz.NET](https://www.quartz-scheduler.net/)
- [Quartz.Net 持久化及 SignalR Core Dashboard 的作法](https://dotblogs.com.tw/nethawk/2024/10/02/quartz-net-dashboard)
- [[ASP.NET Core] 將 Quartz.Net 排程作業 Host 於 ASP.NET Core 網站中，並以 SignalR 實現 Dashboard 頁面](https://dotblogs.com.tw/wasichris/2020/12/16/172524)

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
