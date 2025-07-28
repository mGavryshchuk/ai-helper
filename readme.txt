
docker-compose down
docker ps -a
docker rm -f $(docker ps -aq)
docker rmi -f $(docker images -q)
docker system prune -f --volumes


docker-compose build --no-cache
docker-compose up --build


docker build -t my-fullstack-app .
docker run -p 5173:5173 -p 4000:4000 my-fullstack-app

# docker-compose up --build


Access your services:
ReactJS app: http://localhost:5173
C# backend: http://localhost:4000

