# Umbraco.Community.CSPManager.uSync

[![Umbraco Version](https://img.shields.io/badge/Umbraco-13.0+-%233544B1?style=flat&logo=umbraco)](#)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

uSync support for [Umbraco.Community.CSPManager](https://github.com/Matthew-Wise/Umbraco-CSP-manager) - automatically synchronize your Content Security Policy configurations across Umbraco environments.

## Overview

This package provides uSync handlers, serializers, and trackers to enable automatic synchronization of CSP (Content Security Policy) configurations between Umbraco environments. It supports both backoffice and frontend CSP definitions, ensuring your security policies stay consistent across development, staging, and production environments.

## Version Compatibility

This repository contains two versions to support different Umbraco releases:

| Umbraco Version | Package Version | .NET Target | CSP Manager Version | uSync Version |
|-----------------|-----------------|-------------|---------------------|---------------|
| **v13.0+**      | 1.x             | .NET 8.0    | 1.4.2+              | 13.3.1+       |
| **v16.1+**      | 2.x             | .NET 9.0    | 2.1.0+              | 16.0.4+       |

## Installation

### For Umbraco v16+
```bash
dotnet add package Umbraco.Community.CSPManager.uSync
```

### For Umbraco v13
```bash
dotnet add package Umbraco.Community.CSPManager.uSync --version [v13-compatible-version]
```

## Project Structure

```
src/
├── v13/                                    # Umbraco v13 compatible version
│   ├── Umbraco.Community.CSPManager.uSync/
│   │   ├── Handlers/
│   │   │   └── CspDefinitionHandler.cs
│   │   ├── Serializers/
│   │   │   └── CspDefinitionSerializer.cs
│   │   └── Trackers/
│   │       └── CspDefinitionTracker.cs
│   └── WebSite/                           # Test website for v13
└── v16/                                    # Umbraco v16 compatible version
    ├── Umbraco.Community.CSPManager.uSync/
    │   ├── Handlers/
    │   │   └── CspDefinitionHandler.cs
    │   ├── Serializers/
    │   │   └── CspDefinitionSerializer.cs
    │   └── Trackers/
    │       └── CspDefinitionTracker.cs
    └── WebSite/                           # Test website for v16
```

## Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add/update tests as needed
5. Submit a pull request

When contributing, please ensure changes are made to the appropriate version folder (`v13/` or `v16/`) and test against the corresponding Umbraco version.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Related Projects

- **[Umbraco.Community.CSPManager](https://github.com/Matthew-Wise/Umbraco-CSP-manager)** - The main CSP management package for Umbraco
- **[uSync](https://github.com/KevinJump/uSync9)** - Umbraco synchronization framework