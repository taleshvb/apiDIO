# 🌤️ API Tempo DIO

Exemplo de API ASP.NET 8.0 com Docker e deploy automático no Azure via GitHub Actions.

## 🚀 Executar localmente

```bash
docker build -t apitempodio .
docker run -p 8080:8080 apitempodio
```

Acesse em [http://localhost:8080](http://localhost:8080)

## ☁️ Deploy automático no Azure

Basta dar **push** na branch `main`, e o GitHub Actions fará o deploy no Azure App Service automaticamente.
