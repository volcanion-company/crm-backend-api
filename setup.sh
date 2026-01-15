#!/bin/bash

echo "🚀 CRM SaaS Backend Setup Script"
echo "=================================="
echo ""

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK is not installed. Please install .NET 8 SDK first."
    exit 1
fi

echo "✅ .NET SDK found: $(dotnet --version)"
echo ""

# Navigate to project directory
cd "$(dirname "$0")/src/CrmSaas.Api" || exit

# Restore packages
echo "📦 Restoring NuGet packages..."
dotnet restore
if [ $? -ne 0 ]; then
    echo "❌ Package restore failed"
    exit 1
fi
echo "✅ Packages restored"
echo ""

# Build project
echo "🔨 Building project..."
dotnet build --no-restore
if [ $? -ne 0 ]; then
    echo "❌ Build failed"
    exit 1
fi
echo "✅ Build successful"
echo ""

# Check if EF tools are installed
if ! command -v dotnet-ef &> /dev/null; then
    echo "📥 Installing EF Core tools..."
    dotnet tool install --global dotnet-ef
fi
echo "✅ EF Core tools ready"
echo ""

# Create migrations
echo "🗄️  Creating database migrations..."
dotnet ef migrations add InitialCreate --force
if [ $? -ne 0 ]; then
    echo "⚠️  Migration creation failed (may already exist)"
fi
echo ""

# Update database
echo "📊 Updating database..."
dotnet ef database update
if [ $? -ne 0 ]; then
    echo "❌ Database update failed"
    echo ""
    echo "Please check your connection string in appsettings.json"
    echo "Make sure SQL Server is running and accessible"
    exit 1
fi
echo "✅ Database updated successfully"
echo ""

echo "🎉 Setup complete!"
echo ""
echo "To run the application:"
echo "  cd src/CrmSaas.Api"
echo "  dotnet run"
echo ""
echo "Then open: https://localhost:7000/swagger"
echo ""
echo "Default credentials:"
echo "  Email: admin@default.com"
echo "  Password: Admin@123"
echo ""
