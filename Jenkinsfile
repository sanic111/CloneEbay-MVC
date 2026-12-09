// CI/CD skeleton for Jenkins (the team may use GitHub Actions instead - see .github/workflows/ci.yml)
pipeline {
    agent any
    environment {
        DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    }
    stages {
        stage('Restore') { steps { sh 'dotnet restore CloneEbay.sln' } }
        stage('Build')   { steps { sh 'dotnet build CloneEbay.sln -c Release --no-restore' } }
        stage('Test')    { steps { sh 'dotnet test CloneEbay.sln -c Release --no-build' } }
        stage('Docker image') {
            when { branch 'main' }
            steps { sh 'docker build -t cloneebay-web:${BUILD_NUMBER} .' }
        }
        // TODO (Member 5): push the image to a registry and run `kubectl apply -f deploy/k8s/cloneebay.yaml`
    }
}
