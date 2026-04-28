import React, { useState } from 'react';

const Dashboard = ({ onNavigate }) => {
    const [repos, setRepos] = useState([
        { id: 1, name: 'dotnet/runtime', status: 'Synced', desc: 'Documentation updated 2 hours ago. 145 files analyzed.' },
        { id: 2, name: 'azure/azure-sdk-for-net', status: 'Synced', desc: 'Documentation updated 1 day ago. 892 files analyzed.' }
    ]);

    const handleSync = async (id) => {
        const repo = repos.find(r => r.id === id);
        setRepos(repos.map(r => {
            if (r.id === id) {
                return { ...r, status: 'Syncing...' };
            }
            return r;
        }));

        try {
            const response = await fetch('https://localhost:5001/api/sync', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify({
                    repoPath: repo.isRemote ? null : repo.path,
                    isRemote: repo.isRemote,
                    cloneUrl: repo.isRemote ? repo.cloneUrl : null
                }),
            });

            if (response.ok) {
                setRepos(repos.map(r => {
                    if (r.id === id) {
                        return {
                            ...r,
                            status: 'Synced',
                            desc: repo.isRemote ? 'PR created with updated documentation.' : 'Local documentation updated.'
                        };
                    }
                    return r;
                }));
                alert(repo.isRemote ? 'Sync complete! Check GitHub for the new commit/docs.' : 'Local sync completed successfully!');
            } else {
                const errorText = await response.text();
                throw new Error(errorText || 'Sync failed');
            }
        } catch (error) {
            setRepos(repos.map(r => {
                if (r.id === id) {
                    return { ...r, status: 'Error', desc: `Failed: ${error.message}` };
                }
                return r;
            }));
            alert('Error during sync: ' + error.message);
        }
    };

    const handleAddRepo = () => {
        const type = prompt("Enter type: '1' for Local Path, '2' for Remote GitHub URL");
        if (type !== '1' && type !== '2') return;

        const isRemote = type === '2';
        const displayPrompt = isRemote ? "Enter the GitHub Clone URL (HTTPS):" : "Enter the Display Name for your local project:";
        const valuePrompt = isRemote ? "Enter a display name:" : "Enter the FULL local path (e.g., C:\\Projects\\MyRepo):";

        const input1 = prompt(displayPrompt);
        if (!input1) return;

        const input2 = prompt(valuePrompt);
        if (!input2) return;

        const newRepo = {
            id: repos.length + 1,
            name: isRemote ? input2 : input1,
            path: isRemote ? null : input2,
            cloneUrl: isRemote ? input1 : null,
            isRemote: isRemote,
            status: 'Connected',
            desc: isRemote ? 'Ready to clone and analyze.' : 'Waiting for first local sync.'
        };
        setRepos([...repos, newRepo]);
    };



    return (
        <div className="dashboard-layout">
            <aside className="sidebar">
                <div className="logo">Code-to-Docs<span>AI</span></div>
                <ul className="sidebar-nav">
                    <li><a href="#" className="active">Repos</a></li>
                    <li><a href="#">Sync Logs</a></li>
                    <li><a href="#">Settings</a></li>
                    <li><a href="#">Billing</a></li>
                </ul>
                <div style={{ marginTop: 'auto' }}>
                    <button onClick={() => onNavigate('landing')} style={{ background: 'none', border: 'none', color: 'var(--text-muted)', cursor: 'pointer', fontSize: '0.875rem' }}>
                        ← Back to Home
                    </button>
                </div>
            </aside>

            <main className="main-content">
                <header className="dashboard-header">
                    <h1 className="gradient-text" style={{ fontSize: '2.5rem', marginBottom: 0 }}>Your Repositories</h1>
                    <button onClick={handleAddRepo} className="btn-primary">+ Connect GitHub</button>
                </header>

                <div className="repo-grid">
                    {repos.map(repo => (
                        <div key={repo.id} className="repo-card glass">
                            <span className={`repo-status ${repo.status.toLowerCase().replace('...', '')}`}
                                style={{ color: repo.status === 'Synced' ? '#27c93f' : '#fbbf24' }}>
                                {repo.status}
                            </span>
                            <h3>{repo.name}</h3>
                            <p>{repo.desc}</p>
                            <div className="repo-actions">
                                <button onClick={() => handleSync(repo.id)} className="btn-primary">Sync Now</button>
                                <button className="btn-secondary">View Docs</button>
                            </div>
                        </div>
                    ))}

                    <div className="repo-card glass" style={{ opacity: 0.6, borderStyle: 'dashed' }}>
                        <div style={{ textAlign: 'center', padding: '2rem' }}>
                            <span style={{ fontSize: '2rem', display: 'block', marginBottom: '1rem' }}>➕</span>
                            <p>No more repositories connected.</p>
                            <button onClick={handleAddRepo} className="btn-secondary">Add Repository</button>
                        </div>
                    </div>

                </div>
            </main>
        </div>
    );
};

export default Dashboard;
