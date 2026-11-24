#include <iostream>
#include <string>
#include <cstdint>

#include <WinSock2.h> // work system socket
#include <WS2tcpip.h> // work topology tcp/ip

#pragma comment(lib, "Ws2_32.lib")

auto startServer() -> void {
	// std::cout << "Hello, World!" << '\n';
	WSADATA ws_data;
	// system("pause");
	std::cout << "Initialization socket...\t\t";
	if (!WSAStartup(MAKEWORD(2, 2), &ws_data)) {
		std::cout << "Completed" << '\n';
	}
	else {
		std::cout << "Error\t" << WSAGetLastError() << '\n';
		return;
	}

	SOCKET server_socket = socket(AF_INET, SOCK_STREAM, 0);
	if (server_socket == INVALID_SOCKET) {
		std::cout << "Error: " << WSAGetLastError() << '\n';
		WSACleanup();
		return;
	}
	else {
		std::cout << "Completed" << '\n';
	}

	sockaddr_in server_socket_info;
	SecureZeroMemory(&server_socket_info, sizeof(server_socket_info));
	server_socket_info.sin_family = AF_INET;
	server_socket_info.sin_port = htons(47);
	if (inet_pton(AF_INET, "127.0.0.1", &server_socket_info.sin_addr) <= 0) {
		std::cout << "address translation error via inet_pton()" << '\n';
		closesocket(server_socket);
		WSACleanup();
		return;
	}

	std::cout << "socket binding based on client information" << '\n';
	if (bind(server_socket, (sockaddr*)&server_socket_info, sizeof(server_socket_info)) != 0) {
		std::cout << "Error\t" << WSAGetLastError() << '\n';
		closesocket(server_socket);
		WSACleanup();
		return;
	}

	if (listen(server_socket, SOMAXCONN) == SOCKET_ERROR) {
		std::cout << "Error listen: " << WSAGetLastError() << '\n';
		closesocket(server_socket);
		WSACleanup();
		return;
	}

	sockaddr_in client_socket_info;
	ZeroMemory(&client_socket_info, sizeof(client_socket_info));
	int size_of_client_socket_info = sizeof(client_socket_info);
	SOCKET connected_client_socket = accept(server_socket, (sockaddr*)&client_socket_info, &size_of_client_socket_info);
	if (connected_client_socket == INVALID_SOCKET) {
		std::cout << "Error connection client" << '\n';
		closesocket(server_socket);
		WSACleanup();
		return;
	}
	else {
		std::cout << "Completed" << '\n';
	}

	std::cout << "waiting message from client" << '\n';

	std::string message;
	uint16_t buffer_size = 1024;
	message.resize(buffer_size);

	if (recv(connected_client_socket, message.data(), message.size(), 0) == SOCKET_ERROR) {
		std::cout << "Error: " << WSAGetLastError() << '\n';
		closesocket(connected_client_socket);
		closesocket(server_socket);
		WSACleanup();
		return;
	}
	else {
		std::cout << "get message: " << message << '\n';
	}
	closesocket(connected_client_socket);
	closesocket(server_socket);
	WSACleanup();
}

auto startClient() -> void {
    WSADATA ws_data;
    if (!WSAStartup(MAKEWORD(2, 2), &ws_data)) { std::cout << "Initialization socket...\t\tcompleted\n"; }
    else {
        std::cout << "Initialization socket...\t\terror\t" << WSAGetLastError() << '\n';
        return;
    }
    SOCKET client_socket = socket(AF_INET, SOCK_STREAM, 0);
    if (client_socket == INVALID_SOCKET) {
        std::cout << "Creating socket client...\t\tError=t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        return;
    }
    else {
        std::cout << "Creating socket client...\t\tComplete\n";
    }

    sockaddr_in server_info;
    SecureZeroMemory(&server_info, sizeof(server_info));
    server_info.sin_family = AF_INET;
    inet_pton(AF_INET, "127.0.0.1", &server_info.sin_addr);
    server_info.sin_port = htons(47);

    std::cout << "Connection server...\t\t";
    if (!connect(client_socket, (sockaddr*)&server_info, sizeof(server_info))) { std::cout << "Completed" << '\n'; }
    else {
        std::cout << "Error!\t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        return;
    }

    uint16_t buffer_size = 1024;
    std::string message;
    std::cout << "Enter message: ";
	std::cin.ignore(1024, '\n');
    std::getline(std::cin, message);
    message.resize(buffer_size);
    std::cout << "Sending message...\t\t";
    if (send(client_socket, message.c_str(), message.size(), 0) == SOCKET_ERROR) {
        std::cout << "Error\t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        return;
    }
    else {
        std::cout << "Completed" << '\n';
    }
    closesocket(client_socket);
    WSACleanup();
}

auto main() -> int {
	uint16_t answer;
	while (true) {
		std::cout
			<< "1.Server" << '\n'
			<< "2.Client" << '\n'
			<< ": ";
		std::cin >> answer;

		switch (answer) {
		case 1:
			startServer();
			continue;
		case 2:
			startClient();
			continue;
		default:
			std::cerr << "Error answer" << '\n';
			continue;
		}
	}
	return EXIT_SUCCESS;
}