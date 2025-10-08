# 🧠 DataExtractor

**DataExtractor** is a modular C# application designed to extract and structure information from documents (PDFs, images, or text files), with an architecture prepared for future integration of AI-powered techniques such as **computer vision**, **natural language processing (NLP)**, and **pattern-based parsing**.

It aims to process and interpret documents, producing structured metadata and spreadsheets that catalog document assets such as images, their captions, and the adjacent textual context (paragraphs before and after each image).

---

## 🚀 Features

- 📄 **PDF and Text Extraction**
  - Extracts text, metadata, and embedded images.
  - Supports multi-page and scanned PDFs.

- 🖼️ **Image Analysis**
  - Detects and extracts images and their captions.
  - Identifies contextual paragraphs before and after images.

- 🗂️ **Structured Output**
  - **Saves** extracted data into a SQLite database, metadata JSON file, and an organized spreadsheet containing image assets.
  - Ready for integration with other systems or dashboards.

- 🧩 **Modular Architecture**
  - Components implement `IPdfExtractor`, `ITextExtractor`, and other interfaces for easy extension.
  - Supports dependency injection and testable modules.

---

## 🏗️ Project Structure

```
DataExtractor/
│
├── Controllers/          # API controllers
│
├── Data/                 # Database context & seed data
│   └── AppDbContext.cs
│
├── Migrations/           # EF Core migration files (auto-generated)
│
├── Models/               # Domain entities
│   ├── Enums/            # Enums for model attributes (e.g., UploadStatus)
│   ├── UploadFile.cs
│   ├── Job.cs
│   └── Status.cs
│
├── Services/             # Business logic & reusable components
│   ├── Pdf/              # PDF-related extraction services
│   │   ├── IPdfExtractor.cs
│   │   └── PdfExtractor.cs
|   ├── IQueueService.cs
│   └── QueueService.cs   # Background queue or task orchestrator
│
├── Workers/              # Background/HostedService jobs
│   └── PdfProcessingWorker.cs
│
├── Views/                # Razor views (for MVC)
│
├── wwwroot/              # Public/static files (served directly)
│   ├── uploads/          # Incoming files
│   └── output/           # Extracted content (images, json, etc.)
│
├── Properties/           # launchSettings.json, configs
│
└── README.md
```

---

## ⚙️ Installation & Setup

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [SQLite](https://www.sqlite.org/download.html) (optional, for database output)

### Clone the repository
```bash
git clone https://github.com/yourusername/DataExtractor.git
cd DataExtractor
```

### Restore dependencies
```bash
dotnet restore
```

### Run the application
```bash
dotnet run --project DataExtractor
```

---

## 🧩 Example Usage

You can upload a PDF for extraction using the built-in HTTP endpoint:

```bash
curl -F "file=@path/to/your/document.pdf" http://localhost:5056/upload
```

Results will be stored under:
```
/output/{timestamp}_{filename}/
```

---

## 🧱 Tech Stack

- **Language:** C# (.NET 9)
- **Database:** SQLite
- **Libraries:** EntityFramework / PdfPig

---

## 📚 Roadmap

- [x] Add stored queue protect from service restart
- [x] Add status managemant and failure recovery
- [x] Add threading process parallel ETL
- [ ] Refine ETL process
- [x] Output extracted images
- [x] Output extracted paragraphs
- [ ] Output extracted data as metadata
- [ ] Generate excel report with tumbnails
- [ ] Save extracted data to database
- [ ] Enhance UI for uploads
- [ ] Add UI for extraction pipelines  
- [ ] Integrate with cloud storage (AWS S3, Azure Blob, etc.)  

---

## 🤝 Contributing

Contributions are welcome!  
To contribute:
1. Fork the project  
2. Create a feature branch  
3. Commit your changes  
4. Open a pull request

---

## 🛡️ License

This project is licensed under the **MIT License** — see the [LICENSE](LICENSE) file for details.

---

## 🧩 Maintainer

Developed and maintained by **Rafael Trevizoli** and contributors.
