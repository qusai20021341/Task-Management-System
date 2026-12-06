import { useCallback, useEffect, useState } from "react";
import axios from "axios";
import { FiCheck, FiMail, FiX } from "react-icons/fi";

const API_URL = "https://localhost:7160";

const getErrorMessage = (error, fallback) => {
  const responseMessage = error.response?.data?.message ?? error.response?.data;
  return typeof responseMessage === "string" ? responseMessage : error.message ?? fallback;
};

const Invitations = () => {
  const [invitations, setInvitations] = useState([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState("");
  const [actionError, setActionError] = useState("");
  const [notice, setNotice] = useState("");
  const [actingInvitationId, setActingInvitationId] = useState(null);

  const fetchInvitations = useCallback(async () => {
    const token = localStorage.getItem("accessToken");
    if (!token) throw new Error("You need to sign in to view your invitations.");

    const response = await axios.get(`${API_URL}/api/TeamInvitations/my-invitations`, {
      headers: { Authorization: `Bearer ${token}` },
    });
    if (!Array.isArray(response.data)) {
      throw new Error("The server returned an invalid invitations list.");
    }
    return response.data;
  }, []);

  const loadInvitations = useCallback(async () => {
    setLoading(true);
    setLoadError("");
    try {
      setInvitations(await fetchInvitations());
    } catch (error) {
      setLoadError(getErrorMessage(error, "Unable to load your invitations."));
    } finally {
      setLoading(false);
    }
  }, [fetchInvitations]);

  useEffect(() => {
    let isMounted = true;
    fetchInvitations()
      .then((items) => {
        if (isMounted) setInvitations(items);
      })
      .catch((error) => {
        if (isMounted) setLoadError(getErrorMessage(error, "Unable to load your invitations."));
      })
      .finally(() => {
        if (isMounted) setLoading(false);
      });

    return () => {
      isMounted = false;
    };
  }, [fetchInvitations]);

  const handleInvitation = async (invitation, action) => {
    const invitationId = invitation.invitationId ?? invitation.id;
    if (invitationId == null) {
      setActionError("This invitation is missing its ID.");
      return;
    }

    setActingInvitationId(invitationId);
    setActionError("");
    setNotice("");
    try {
      const token = localStorage.getItem("accessToken");
      if (!token) throw new Error("You need to sign in to manage invitations.");

      await axios.post(
        `${API_URL}/api/TeamInvitations/${action}/${invitationId}`,
        {},
        { headers: { Authorization: `Bearer ${token}` } }
      );
      setInvitations((current) =>
        current.filter((item) => (item.invitationId ?? item.id) !== invitationId)
      );
      setNotice(action === "accepte" ? "Invitation accepted." : "Invitation declined.");
    } catch (error) {
      setActionError(getErrorMessage(error, `Unable to ${action === "accepte" ? "accept" : "reject"} this invitation.`));
    } finally {
      setActingInvitationId(null);
    }
  };

  const pendingCount = invitations.filter(
    (invitation) => (invitation.status ?? "Pending").toLowerCase() === "pending"
  ).length;

  return (
    <main className="friends-page invitations-page">
      <div className="friends-container">
        <section className="friends-workspace">
          <div className="friends-section-heading">
            <div>
              <h1>Team invitations</h1>
              <p>
                {pendingCount} pending {pendingCount === 1 ? "invitation" : "invitations"} waiting for you.
              </p>
            </div>
          </div>

          {notice && <p className="friends-notice" role="status">{notice}</p>}
          {actionError && <p className="friends-error" role="alert">{actionError}</p>}
          {loadError && <p className="friends-error" role="alert">{loadError}</p>}

          {loading ? (
            <p className="friends-loading">Loading invitations...</p>
          ) : loadError ? (
            <button
              className="friends-action-button"
              type="button"
              onClick={() => {
                setLoading(true);
                setLoadError("");
                loadInvitations();
              }}
            >
              Try again
            </button>
          ) : invitations.length === 0 ? (
            <div className="friends-empty-state">
              <FiMail />
              <h2>No team invitations</h2>
              <p>When someone invites you to a team, you'll see it here.</p>
            </div>
          ) : (
            <div className="invitations-list">
              {invitations.map((invitation) => {
                const invitationId = invitation.invitationId ?? invitation.id;
                const isPending = (invitation.status ?? "Pending").toLowerCase() === "pending";
                const isActing = actingInvitationId === invitationId;
                const teamName = invitation.teamName ?? "A team";
                const inviterName = invitation.invitedByName ?? "A team owner";

                return (
                  <article className="invitation-card" key={invitationId ?? `${teamName}-${inviterName}`}>
                    <div className="friend-avatar invitation-avatar" aria-hidden="true">
                      {teamName.trim().slice(0, 2).toUpperCase()}
                    </div>
                    <div className="invitation-details">
                      <h2>{teamName}</h2>
                      <p>Invited by {inviterName}</p>
                      {invitation.createdAt && (
                        <time dateTime={invitation.createdAt}>
                          {new Date(invitation.createdAt).toLocaleDateString()}
                        </time>
                      )}
                    </div>
                    {isPending ? (
                      <div className="invitation-actions">
                        <button
                          className="friends-action-button"
                          type="button"
                          disabled={isActing}
                          onClick={() => handleInvitation(invitation, "accepte")}
                        >
                          <FiCheck /> {isActing ? "Please wait..." : "Accept"}
                        </button>
                        <button
                          className="friends-remove-button"
                          type="button"
                          disabled={isActing}
                          onClick={() => handleInvitation(invitation, "reject")}
                        >
                          <FiX /> Reject
                        </button>
                      </div>
                    ) : (
                      <span className="invitation-status">{invitation.status}</span>
                    )}
                  </article>
                );
              })}
            </div>
          )}
        </section>
      </div>
    </main>
  );
};

export default Invitations;
