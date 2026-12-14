#include "TcpServer.hpp"

#include "TcpClient.hpp"

#include <algorithm>
#include <iostream>
#include <print>

TcpServer::~TcpServer() {
    close();
}

auto TcpServer::listen(uint16_t port, int backlog) -> bool {
    close();
    listenSocket_ = ::socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (listenSocket_ == kInvalidSocket) {
        std::println(stderr, "[TCP] server socket() failed");
        return false;
    }

    int yes = 1;
#ifdef _WIN32
    setsockopt(listenSocket_, SOL_SOCKET, SO_REUSEADDR, reinterpret_cast<const char*>(&yes), sizeof(yes));
#else
    setsockopt(listenSocket_, SOL_SOCKET, SO_REUSEADDR, &yes, sizeof(yes));
#endif

    sockaddr_in addr{};
    addr.sin_family = AF_INET;
    addr.sin_port = htons(port);
    addr.sin_addr.s_addr = htonl(INADDR_ANY);

    if (::bind(listenSocket_, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) != 0) {
        std::println(stderr, "[TCP] bind() failed on port {}", port);
        close();
        return false;
    }

    if (::listen(listenSocket_, backlog) != 0) {
        std::println(stderr, "[TCP] listen() failed");
        close();
        return false;
    }

    // Timeout so acceptLoop can periodically check `running`.
    setSocketRecvTimeout(listenSocket_, 1000);
    return true;
}

auto TcpServer::acceptLoop(std::atomic<bool>& running, std::vector<Peer>& peers, std::mutex& peersMutex,
                           const std::string& selfId, const std::string& selfNick) -> void {
    while (running.load()) {
        if (!isOpen()) {
            break;
        }

        sockaddr_in clientAddr{};
#ifdef _WIN32
        int len = sizeof(clientAddr);
#else
        socklen_t len = sizeof(clientAddr);
#endif
        SocketHandle clientSock = ::accept(listenSocket_, reinterpret_cast<sockaddr*>(&clientAddr), &len);
        if (clientSock == kInvalidSocket) {
            // timeout/error - continue and re-check running flag
            continue;
        }

        char ipBuf[INET_ADDRSTRLEN] = {}; // TODO заменить char
        std::string clientIp = "unknown";
        if (inet_ntop(AF_INET, &clientAddr.sin_addr, ipBuf, sizeof(ipBuf)) != nullptr) {
            clientIp = ipBuf;
        }

        setSocketRecvTimeout(clientSock, 2000);
        handleClient(clientSock, clientIp, peers, peersMutex, selfId, selfNick);
        closeSocket(clientSock);
    }
}

auto TcpServer::close() -> void {
    closeSocket(listenSocket_);
}

auto TcpServer::isOpen() const -> bool {
    return listenSocket_ != kInvalidSocket;
}

auto TcpServer::setSocketRecvTimeout(SocketHandle sock, int milliseconds) -> bool {
#ifdef _WIN32
    DWORD timeout = static_cast<DWORD>(milliseconds);
    return setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO, reinterpret_cast<const char*>(&timeout), sizeof(timeout)) == 0;
#else
    timeval tv{};
    tv.tv_sec = milliseconds / 1000;
    tv.tv_usec = (milliseconds % 1000) * 1000;
    return setsockopt(sock, SOL_SOCKET, SO_RCVTIMEO, &tv, sizeof(tv)) == 0;
#endif
}

auto TcpServer::sendAll(SocketHandle sock, const std::string& data) -> bool {
    size_t total = 0;
    while (total < data.size()) {
        const int sent = ::send(sock, data.data() + total, static_cast<int>(data.size() - total), 0);
        if (sent <= 0) {
            return false;
        }
        total += static_cast<size_t>(sent);
    }
    return true;
}

auto TcpServer::recvLine(SocketHandle sock, std::string& line) -> bool {
    line.clear();
    std::string buffer;
    char ch = 0;
    while (true) {
        const int n = ::recv(sock, &ch, 1, 0);
        if (n <= 0) {
            if (!buffer.empty()) {
                line = buffer;
                return true;
            }
            return false;
        }
        buffer.push_back(ch);
        if (ch == '\n') {
            break;
        }
        if (buffer.size() > 8192) {
            break;
        }
    }
    line = buffer;
    return true;
}

auto TcpServer::handleClient(SocketHandle clientSock, const std::string& clientIp, std::vector<Peer>& peers,
                             std::mutex& peersMutex, const std::string& selfId, const std::string& selfNick) -> void {
    std::string line;
    if (!recvLine(clientSock, line)) {
        return;
    }
    ChatMessage msg;
    if (!parseMessage(line, msg)) {
        std::cerr << "[TCP] Invalid message from " << clientIp << ": " << line << "\n";
        return;
    }

    // Update/remember peer by sender id and incoming IP.
    {
        std::lock_guard<std::mutex> lock(peersMutex);

        // TODO заменить это на что-то другое
        auto it = std::find_if(peers.begin(), peers.end(), [&](const Peer& p) { return p.id == msg.senderId; });

        if (it == peers.end()) {
            peers.push_back(Peer{msg.senderId, msg.nick, clientIp, kChatPort, std::chrono::steady_clock::now()});
        } else {
            it->nick = msg.nick;
            it->ip = clientIp;
            it->lastSeen = std::chrono::steady_clock::now();
        }
    }

    if (msg.type == "MSG") {
        // TODO заменить это на println()
        std::cout << "\n[MSG] " << msg.nick << " (" << msg.senderId << ") @" << clientIp << ": " << msg.payload << '\n';
        std::cout << "> " << std::flush;

        // Send ACK back to sender.
        const std::string ack = makeMessage("ACK", selfId, selfNick, "OK");
        sendAll(clientSock, ack);

        // Alternative (active connect back) is not required when we already have this socket.
    } else if (msg.type == "ACK") {
        // TODO заменить на println();
        std::cout << "\n[ACK] from " << msg.nick << " (" << msg.senderId << "): " << msg.payload << std::endl;
        std::cout << "> " << std::flush;
    } else {
        std::cout << "\n[TCP] " << msg.type << " from " << msg.nick << " (" << msg.senderId << ")\n";
        std::cout << "> " << std::flush;
    }
}
