pipeline {
    agent any
    parameters {
        string(name: 'APP_SERIAL_NUMBER', defaultValue: 'INVALID', description: 'Customer Serial number')
        string(name: 'APP_EXPIRATION_DATE', defaultValue: '2026-01-05', description: 'End Date')
    }
    environment {
        SONAR_SCANNER_TOOL = 'SonarScanner for MSBuild'
        FINAL_DESTINATION = 'C:\\Docker\\Production_Environment_V3\\Api.Config\\dump'
        DOTNET_OUTPUT_FOLDER = 'out'
        DOCKER_COMPOSE_PATH = 'C:\\Docker\\Production_Environment_V3'
        DOCKER_SERVICE = 'prod-v3-platform-api-balloon-config'
                
        DOCKER_IMAGE_NAME = 'production_environment_v3-prod-v3-platform-api-balloon-config'
        DOCKER_HUB_REPO = 'kneoautomation/production-prod-v3-platform-api-balloon-config'
        IMAGE_TAG = 'latest'
        DOCKER_CREDENTIALS_ID = 'DockerHub' // Your Docker Hub credentials ID
    }

    stages {

        stage('Generate Production Build') {
            steps {
                script {
                    // Generate the production build
                    bat "dotnet publish -c Release -o ${env.DOTNET_OUTPUT_FOLDER}"
                }
            }
        }
        
        stage('Move Build Output') {
            steps {
                script {
                    // Move all files from the .NET build output directory to the target folder
                    bat """
                        if exist "${env.FINAL_DESTINATION}" (
                            echo Deleting old files...
                            del /Q /S "${env.FINAL_DESTINATION}\\*"
                            rmdir /S /Q "${env.FINAL_DESTINATION}"
                        )
                        echo Creating new production folder...
                        mkdir "${env.FINAL_DESTINATION}"
                        echo Moving new files...
                        xcopy /E /I /Y "${env.DOTNET_OUTPUT_FOLDER}\\*" "${env.FINAL_DESTINATION}\\"
                    """
                }
            }
        }

        stage('Build and Deploy Docker Image') {
            steps {
                script {
                    // Change directory to where the docker-compose.yml file is located
                    dir("${env.DOCKER_COMPOSE_PATH}") {
                        // Build and run the Docker container in detached mode
                        bat "docker logout"
                        bat "docker-compose up -d --build ${env.DOCKER_SERVICE}"
                    }
                }
            }
        }

        stage('Tag and Push Docker Image') {
            steps {
                script {
                    // Login to Docker Hub using username and password stored as Jenkins credentials
                    withCredentials([usernamePassword(credentialsId: 'DockerToken', usernameVariable: 'USERNAME', passwordVariable: 'PASSWORD')]) {
                        // Perform Docker login using the password directly in the command
                        bat "docker login -u %USERNAME% -p %PASSWORD%"

                        // Tag the Docker image with a new tag
                        def newTag = "latest" // Or use a different tag strategy if needed
                        bat "docker tag ${env.DOCKER_IMAGE_NAME} ${env.DOCKER_HUB_REPO}:${env.IMAGE_TAG}"

                        // Push the Docker image to Docker Hub
                        bat "docker push ${env.DOCKER_HUB_REPO}:${newTag}"
                    }
                }
            }
        }
    }

    post { 
        always { 
            bat "docker logout"
            cleanWs()
            echo "Clean all Files"
        }
    }
}
