import React from 'react';

const LandingPage = ({ onNavigate }) => {
    return (
        <>
            <header className="glass-header">
                <nav className="container">
                    <div className="logo">Code-to-Docs<span>AI</span></div>
                    <ul className="nav-links">
                        <li><a href="#features">Features</a></li>
                        <li><a href="#demo">Demo</a></li>
                        <li><button onClick={() => onNavigate('dashboard')} className="btn-primary">Dashboard</button></li>
                    </ul>
                </nav>
            </header>

            <main>
                <section className="hero">
                    <div className="container">
                        <div className="hero-content">
                            <h1 className="gradient-text">Your Code, Documented by AI. <span>Instantly.</span></h1>
                            <p className="hero-subtitle">Code-to-Docs uses .NET 9 Roslyn analysis and Azure OpenAI to keep your documentation in sync with every commit.</p>
                            <div className="hero-actions">
                                <button onClick={() => onNavigate('dashboard')} className="btn-primary btn-large">Connect Repository</button>
                                <a href="#demo" className="btn-secondary btn-large">Watch Demo</a>
                            </div>
                        </div>
                    </div>
                    <div className="hero-visual">
                        <div className="code-card glass">
                            <div className="card-header">
                                <span className="dot red"></span>
                                <span className="dot yellow"></span>
                                <span className="dot green"></span>
                                <span className="filename">UserService.cs</span>
                            </div>
                            <pre><code><span className="keyword">public class</span> <span className="class-name">UserService</span><br />
                                {'{\n'}
                                <span className="comment">/// &lt;summary&gt;</span><br />
                                <span className="comment">/// Fetches user by ID.</span><br />
                                <span className="comment">/// &lt;/summary&gt;</span><br />
                                <span className="keyword">public async Task</span>&lt;<span className="type">User</span>&gt; <span className="method">GetUser</span>(<span class="type">int</span> id) <br />
                                {'{ \n        // ... \n    '}{'}\n'}
                                {'}'}</code></pre>
                        </div>
                        <div className="arrow">→</div>
                        <div className="doc-card glass">
                            <div className="card-header">
                                <span className="filename">API_REFERENCE.md</span>
                            </div>
                            <div className="doc-content">
                                <h3>UserService</h3>
                                <p>Manages user-related operations.</p>
                                <h4>Methods</h4>
                                <ul>
                                    <li><strong>GetUser(int id)</strong>: Asynchronously retrieves a user by their unique identifier.</li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </section>

                <section id="features" class="features">
                    <div className="container">
                        <h2 className="section-title">Everything you need to stay in sync.</h2>
                        <div className="feature-grid">
                            <div className="feature-card glass">
                                <div className="icon">🔍</div>
                                <h3>Roslyn Analysis</h3>
                                <p>Deep code understanding using official .NET 9 analysis tools.</p>
                            </div>
                            <div className="feature-card glass">
                                <div className="icon">🤖</div>
                                <h3>AI-Powered</h3>
                                <p>Azure OpenAI generates human-readable READMEs and changelogs.</p>
                            </div>
                            <div className="feature-card glass">
                                <div className="icon">⚡</div>
                                <h3>Instant Updates</h3>
                                <p>Automatic PRs on every push to your repository.</p>
                            </div>
                        </div>
                    </div>
                </section>
            </main>

            <footer>
                <div className="container">
                    <p>&copy; 2026 Code-to-Docs AI. Built for .NET Teams.</p>
                </div>
            </footer>
        </>
    );
};

export default LandingPage;
