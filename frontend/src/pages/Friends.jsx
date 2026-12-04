import { useCallback, useEffect, useMemo, useState } from "react";
import axios from "axios";
import { FiCheck, FiSearch, FiUserPlus, FiX } from "react-icons/fi";

const API_URL = "https://localhost:7160";

const getAuthConfig = () => {
  const token = localStorage.getItem("accessToken");
  if (!token) {
    throw new Error("You need to sign in to manage friends.");
  }
  return { headers: { Authorization: `Bearer ${token}` } };
};

const getArrayData = (data, label) => {
  if (Array.isArray(data)) {
    return data;
  }
  throw new Error(`The server returned an invalid ${label} list.`);
};

const getPerson = (value) => {
  if (!value || typeof value !== "object") {
    return null;
  }
  const person = value.userDetails ?? value.user ?? value;
  const userId = person.userId ?? person.id;
  if (userId == null) {
    return null;
  }
  const firstName = person.firstName ?? "";
  const lastName = person.lastName ?? "";
  return {
    userId,
    firstName,
    lastName,
    name: person.fullName ?? (`${firstName} ${lastName}`.trim() || person.username || "User"),
    username: person.username ?? "",
  };
};

const getRequestPerson = (request, requestType) => {
  const isReceived = requestType === "received";
  const person = getPerson(
    isReceived
      ? request.sender ?? request.senderUser ?? request.senderDetails ?? request.requester ?? request.userDetails ?? request.user
      : request.receiver ?? request.receiverUser ?? request.receiverDetails ?? request.recipient ?? request.userDetails ?? request.user
  );
  const userId = person?.userId ?? (isReceived ? request.senderId : request.receiverId);
  if (userId == null) return null;

  const name = isReceived
    ? request.senderName ?? person?.name
    : request.receiverName ?? person?.name;
  return {
    userId,
    name: name || (isReceived ? "Sender" : "Recipient"),
    username: person?.username ?? "",
  };
};

const getInitials = (name) =>
  name
    .split(" ")
    .map((part) => part[0])
    .join("")
    .slice(0, 2)
    .toUpperCase();

const avatarColors = ["#ea580c", "#2563eb", "#16a34a", "#7c3aed", "#0891b2", "#db2777"];

const Friends = () => {
  const [friends, setFriends] = useState([]);
  const [receivedRequests, setReceivedRequests] = useState([]);
  const [sentRequests, setSentRequests] = useState([]);
  const [searchResults, setSearchResults] = useState([]);
  const [activeTab, setActiveTab] = useState("friends");
  const [friendsSearch, setFriendsSearch] = useState("");
  const [discoverSearch, setDiscoverSearch] = useState("");
  const [loading, setLoading] = useState({ friends: true, received: true, sent: true, discover: false });
  const [errors, setErrors] = useState({});
  const [notice, setNotice] = useState("");
  const [sendingId, setSendingId] = useState(null);
  const [actingRequestId, setActingRequestId] = useState(null);

  const loadCollection = useCallback(async (endpoint, label, setter, stateKey) => {
    setLoading((current) => ({ ...current, [stateKey]: true }));
    setErrors((current) => ({ ...current, [stateKey]: "" }));
    try {
      const response = await axios.get(`${API_URL}${endpoint}`, getAuthConfig());
      setter(getArrayData(response.data, label));
    } catch (error) {
      setErrors((current) => ({
        ...current,
        [stateKey]: error.response?.data?.message ?? error.message ?? `Unable to load ${label}.`,
      }));
    } finally {
      setLoading((current) => ({ ...current, [stateKey]: false }));
    }
  }, []);

  const loadFriends = useCallback(
    () => loadCollection("/api/FriendRequests/friends", "friends", setFriends, "friends"),
    [loadCollection]
  );
  const loadReceivedRequests = useCallback(
    () => loadCollection("/api/FriendRequests/received-requests", "received requests", setReceivedRequests, "received"),
    [loadCollection]
  );
  const loadSentRequests = useCallback(
    () => loadCollection("/api/FriendRequests/sent-requests", "sent requests", setSentRequests, "sent"),
    [loadCollection]
  );

  useEffect(() => {
    loadFriends();
    loadReceivedRequests();
    loadSentRequests();
  }, [loadFriends, loadReceivedRequests, loadSentRequests]);

  useEffect(() => {
    const query = discoverSearch.trim();
    if (!query) {
      setSearchResults([]);
      setErrors((current) => ({ ...current, discover: "" }));
      setLoading((current) => ({ ...current, discover: false }));
      return undefined;
    }

    const controller = new AbortController();
    const timeoutId = setTimeout(async () => {
      setLoading((current) => ({ ...current, discover: true }));
      setErrors((current) => ({ ...current, discover: "" }));
      try {
        const response = await axios.get(`${API_URL}/api/Users/search-username`, {
          ...getAuthConfig(),
          params: { username: query },
          signal: controller.signal,
        });
        setSearchResults(getArrayData(response.data, "user search").map(getPerson).filter(Boolean));
      } catch (error) {
        if (!axios.isCancel(error)) {
          setErrors((current) => ({
            ...current,
            discover: error.response?.data?.message ?? error.message ?? "Unable to search for users.",
          }));
          setSearchResults([]);
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading((current) => ({ ...current, discover: false }));
        }
      }
    }, 300);

    return () => {
      clearTimeout(timeoutId);
      controller.abort();
    };
  }, [discoverSearch]);

  const filteredFriends = useMemo(() => {
    const query = friendsSearch.trim().toLowerCase();
    return friends.map(getPerson).filter(Boolean).filter((person) =>
      `${person.name} ${person.username}`.toLowerCase().includes(query)
    );
  }, [friends, friendsSearch]);

  const pendingRequestUserIds = useMemo(
    () => new Set(sentRequests.map((request) => getRequestPerson(request, "sent")?.userId).filter(Boolean)),
    [sentRequests]
  );
  const friendUserIds = useMemo(
    () => new Set(friends.map((friend) => getPerson(friend)?.userId).filter(Boolean)),
    [friends]
  );
  const filteredSearchResults = searchResults.filter(
    (person) => !friendUserIds.has(person.userId)
  );

  const sendRequest = async (receiverId) => {
    setSendingId(receiverId);
    setNotice("");
    setErrors((current) => ({ ...current, action: "" }));
    try {
      await axios.post(
        `${API_URL}/api/FriendRequests/send-request`,
        { receiverId },
        getAuthConfig()
      );
      setNotice("Friend request sent.");
      await loadSentRequests();
    } catch (error) {
      setErrors((current) => ({
        ...current,
        action: error.response?.data?.message ?? error.message ?? "Unable to send friend request.",
      }));
    } finally {
      setSendingId(null);
    }
  };

  const handleReceivedRequest = async (request, action) => {
    const requestId = request.friendRequestId ?? request.id;
    if (requestId == null) {
      setErrors((current) => ({ ...current, action: "This request is missing its request ID." }));
      return;
    }

    setActingRequestId(requestId);
    setErrors((current) => ({ ...current, action: "" }));
    try {
      await axios.post(`${API_URL}/api/FriendRequests/${action}/${requestId}`, {}, getAuthConfig());
      setReceivedRequests((current) =>
        current.filter((item) => (item.friendRequestId ?? item.id) !== requestId)
      );
      if (action === "accept") {
        await loadFriends();
      }
      setNotice(action === "accept" ? "Friend request accepted." : "Friend request rejected.");
    } catch (error) {
      setErrors((current) => ({
        ...current,
        action: error.response?.data?.message ?? error.message ?? `Unable to ${action} friend request.`,
      }));
    } finally {
      setActingRequestId(null);
    }
  };

  const deleteSentRequest = async (request) => {
    const requestId = request.friendRequestId ?? request.id;
    if (requestId == null) {
      setErrors((current) => ({ ...current, action: "This request is missing its request ID." }));
      return;
    }

    setActingRequestId(requestId);
    setErrors((current) => ({ ...current, action: "" }));
    try {
      await axios.delete(`${API_URL}/api/FriendRequests/delete/${requestId}`, getAuthConfig());
      setSentRequests((current) =>
        current.filter((item) => (item.friendRequestId ?? item.id) !== requestId)
      );
      setNotice("Sent friend request deleted.");
    } catch (error) {
      setErrors((current) => ({
        ...current,
        action: error.response?.data?.message ?? error.message ?? "Unable to delete sent request.",
      }));
    } finally {
      setActingRequestId(null);
    }
  };

  const people = activeTab === "friends"
    ? filteredFriends
    : activeTab === "discover"
      ? filteredSearchResults
      : activeTab === "received"
        ? receivedRequests
        : sentRequests;
  const currentLoadingKey = activeTab === "discover" ? "discover" : activeTab;
  const currentError = errors[currentLoadingKey] || errors.action;

  const renderPersonCard = (person, action) => (
    <article className="friend-card" key={person.userId}>
      <div className="friend-avatar" style={{ backgroundColor: avatarColors[person.userId % avatarColors.length] }}>
        {getInitials(person.name)}
      </div>
      <div className="friend-person-info">
        <h4>{person.name}</h4>
      </div>
      <div className="friend-card-actions">{action}</div>
    </article>
  );

  const renderRequestCard = (request, requestType) => {
    const person = getRequestPerson(request, requestType);
    const requestId = request.friendRequestId ?? request.id;
    if (!person) {
      return (
        <article className="friend-card" key={requestId ?? JSON.stringify(request)}>
          <div className="friend-person-info">
            <h4>Request details unavailable</h4>
            <span className="friend-username">The server response did not include user information.</span>
          </div>
        </article>
      );
    }

    const busy = actingRequestId === requestId;
    const action = requestType === "received" ? (
      <>
        <button className="friends-action-button" disabled={busy} onClick={() => handleReceivedRequest(request, "accept")}>
          <FiCheck /> Accept
        </button>
        <button className="friends-remove-button" disabled={busy} onClick={() => handleReceivedRequest(request, "reject")}>
          <FiX /> Reject
        </button>
      </>
    ) : (
      <button className="friends-remove-button" disabled={busy} onClick={() => deleteSentRequest(request)}>
        <FiX /> Cancel
      </button>
    );
    return renderPersonCard(person, action);
  };

  const content = activeTab === "friends"
    ? people.map((person) => renderPersonCard(person, null))
    : activeTab === "discover"
      ? people.map((person) => renderPersonCard(
        person,
        <button
          className="friends-action-button"
          disabled={sendingId === person.userId || pendingRequestUserIds.has(person.userId)}
          onClick={() => sendRequest(person.userId)}
        >
          <FiUserPlus />
          {pendingRequestUserIds.has(person.userId) ? "Request sent" : sendingId === person.userId ? "Sending..." : "Add friend"}
        </button>
      ))
      : people.map((request) => renderRequestCard(request, activeTab));

  const tabTitle = {
    friends: "All friends",
    discover: "Search results",
    received: "Received requests",
    sent: "Sent requests",
  }[activeTab];

  return (
    <main className="friends-page">
      <div className="friends-container">
        <section className="friends-workspace">
          <div className="friends-section-heading">
            <div>
              <h1>Friends</h1>
              <p>{friends.length} friends · Search your friends or find new people.</p>
            </div>
            <button className="friends-action-button" onClick={() => setActiveTab("discover")}>
              <FiUserPlus /> Find friends
            </button>
          </div>

          <div className="friends-toolbar">
            <div className="friends-tabs" role="tablist" aria-label="Friends views">
              {[
                ["friends", "My friends", friends.length],
                ["discover", "Find people"],
                ["received", "Received", receivedRequests.length],
                ["sent", "Sent", sentRequests.length],
              ].map(([tab, label, count]) => (
                <button
                  key={tab}
                  className={`friends-tab ${activeTab === tab ? "active" : ""}`}
                  onClick={() => setActiveTab(tab)}
                  role="tab"
                  aria-selected={activeTab === tab}
                >
                  {label}{count !== undefined && <span>{count}</span>}
                </button>
              ))}
            </div>
            <label className="friends-search">
              <FiSearch aria-hidden="true" />
              <input
                type="search"
                value={activeTab === "friends" ? friendsSearch : activeTab === "discover" ? discoverSearch : ""}
                onChange={(event) => {
                  if (activeTab === "friends") setFriendsSearch(event.target.value);
                  if (activeTab === "discover") setDiscoverSearch(event.target.value);
                }}
                placeholder={activeTab === "friends" ? "Search your friends..." : activeTab === "discover" ? "Search by username..." : "Requests are listed below"}
                aria-label={activeTab === "friends" ? "Search your friends" : "Search by username"}
                disabled={activeTab === "received" || activeTab === "sent"}
              />
            </label>
          </div>

          <div className="friends-results-heading">
            <div>
              <h2>{tabTitle}</h2>
              <span>{people.length} {people.length === 1 ? "person" : "people"}</span>
            </div>
          </div>

          {notice && <p className="friends-notice" role="status">{notice}</p>}
          {currentError && <p className="friends-error" role="alert">{currentError}</p>}

          {loading[currentLoadingKey] ? (
            <p className="friends-loading">Loading...</p>
          ) : people.length > 0 ? (
            <div className="friends-grid">{content}</div>
          ) : (
            <div className="friends-empty-state">
              <FiSearch />
              <h2>
                {activeTab === "friends" ? "No friends found" :
                  activeTab === "discover" ? (discoverSearch.trim() ? "No people found" : "Search for people") :
                    activeTab === "received" ? "No received requests" : "No sent requests"}
              </h2>
              <p>
                {activeTab === "discover" && !discoverSearch.trim()
                  ? "Search by username to find people and send a friend request."
                  : activeTab === "friends"
                    ? "Try a different name or username."
                    : "There are no requests to show right now."}
              </p>
              {activeTab === "friends" && <button onClick={() => setFriendsSearch("")}>Clear search</button>}
            </div>
          )}
        </section>
      </div>
    </main>
  );
};

export default Friends;
