
docker compose down
docker ps -a
docker rm -f $(docker ps -aq)
docker rmi -f $(docker images -q)
docker system prune -f --volumes


docker compose build --no-cache
docker compose up --build


docker build -t my-fullstack-app .
docker run -p 5173:5173 -p 4000:4000 my-fullstack-app

# docker-compose up --build


Access your services:
ReactJS app: http://localhost:5173
C# backend: http://localhost:4000



docker build -t strands-container .
docker run -p 5000:5000 strands-container

curl -X POST http://localhost:5000/invoke_agent \
-H "Content-Type: application/json" \
-d '{
      "agent_name": "wintermute",
      "prompt": "Generate client profile."
    }'



advanced:
https://strandsagents.com/latest/documentation/docs/examples/deploy_to_eks/
