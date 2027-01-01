// Match the submitted text before the URL parser can erase dot segments,
// port 443, empty credentials, backslashes, control characters or empty queries.
// Every permitted route below is reconstructed from its own narrow grammar.
export function parts(raw) {
  if (typeof raw!=='string' || raw.length>1000 || /[^\x21-\x7e]|[\\#]/.test(raw)) return {};
  const match=/^https:\/\/([a-z0-9.-]+)(\/.*)$/i.exec(raw);
  return match ? {host:match[1].toLowerCase(),path:match[2]} : {};
}
const itchServices=new Set(('www www2 itch itchio admin api app assets cdn static img images uploads upload download downloads '+
  'help support docs dev status login auth oauth accounts account id secure payments pay store billing widget embed '+
  'community dashboard profile users links redirect games team-support forum blog files local localhost').split(' '));
const reservedPaths=new Set(('download downloads upload uploads file files play embed widget archive buy purchase checkout '+
  'cart claim claim-key get-key redeem keys access rewards order pay account accounts settings dashboard admin '+
  'login logout register signup oauth auth authorize profile users follow followers following posts devlog comments '+
  'community collections collection library report support redirect link links go out api edit manage ratings rate '+
  'games projects jam jams feed search oauth2 payments payment donate sales sale bundle bundles presskit').split(' '));

export function itchPage(raw) {
  const {host,path}=parts(raw);
  if (!host) return '';
  const name=/^([a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?)\.itch\.io$/.exec(host)?.[1];
  const slug=/^\/([a-z0-9][a-z0-9_-]{0,199})\/?$/i.exec(path)?.[1]?.toLowerCase();
  if (!name || name.startsWith('xn--') || itchServices.has(name) || !slug || reservedPaths.has(slug)) return '';
  return 'https://'+host+'/'+slug;
}

// A Spawn game is hosted by Spawn. Reject developer branches, invites,
// credentials, encoded separators and every route except a game address.
export function spawnPage(raw) {
  const {host,path}=parts(raw);
  if(host!=='www.spawn.co'&&host!=='spawn.co')return '';
  const address=/^\/@([a-z0-9_-]{1,64})\/([a-z0-9_-]{1,160})\/?$/i.exec(path);
  if(!address||!/[a-z0-9]/i.test(address[1])||!/[a-z0-9]/i.test(address[2]))return '';
  return 'https://www.spawn.co/@'+address[1].toLowerCase()+'/'+address[2].toLowerCase();
}
export const primaryPage=raw=>itchPage(raw)||spawnPage(raw);

// Locale and optional trailing slash are not part of product identity.
export function epicPage(raw) {
  const {host,path}=parts(raw);
  if(host!=='store.epicgames.com')return '';
  const slug=/^\/(?:[a-z]{2}(?:-[a-z]{2,4})?\/)?p\/([a-z0-9][a-z0-9_-]{0,199})\/?$/i.exec(path)?.[1]?.toLowerCase();
  return slug&&!reservedPaths.has(slug)?'https://store.epicgames.com/en-US/p/'+slug:'';
}
export function gogPage(raw) {
  const {host,path}=parts(raw);
  if(host!=='www.gog.com'&&host!=='gog.com')return '';
  const slug=/^\/(?:[a-z]{2}(?:-[a-z]{2,4})?\/)?game\/([a-z0-9][a-z0-9_-]{0,199})\/?$/i.exec(path)?.[1]?.toLowerCase();
  return slug&&!reservedPaths.has(slug)?'https://www.gog.com/en/game/'+slug:'';
}

export function steamPage(raw) {
  const {host,path}=parts(raw);
  if (host!=='store.steampowered.com') return '';
  const match=/^\/app\/(\d{1,10})(?:\/([a-z0-9_-]{1,200}))?\/?$/i.exec(path);
  if (!match || reservedPaths.has(match[2]?.toLowerCase())) return '';
  const id=Number(match[1]);
  return id>0 && id<=4294967295 ? 'https://store.steampowered.com/app/'+id : '';
}

// Destination always comes from a reviewed record. Never forward input query
// parameters or use another host as a fallback for a missing store.
export function listingDestination(game,store='itch') {
  const primary=primaryPage(game?.url);
  if (!primary || primary!==game.url) return '';
  if (store==='itch') return itchPage(primary);
  if (store==='spawn') return spawnPage(primary);
  const product=store==='steam'?steamPage(game.steam):store==='epic'?epicPage(game.epic):store==='gog'?gogPage(game.gog):'';
  return product && product===game[store] ? product : '';
}

export function trailerURL(raw) {
  const {host,path}=parts(raw);
  let id;
  if (['www.youtube.com','youtube.com','m.youtube.com'].includes(host)) {
    id=/^\/watch\?v=([\w-]{11})$/.exec(path)?.[1] ||
      /^\/(?:shorts|embed|live)\/([\w-]{11})\/?$/.exec(path)?.[1];
  } else if (host==='youtu.be') id=/^\/([\w-]{11})\/?$/.exec(path)?.[1];
  if (id) return 'https://www.youtube.com/watch?v='+id;
  const vimeo=(host==='vimeo.com'||host==='www.vimeo.com') ? /^\/([1-9]\d{0,11})\/?$/.exec(path) :
    host==='player.vimeo.com' ? /^\/video\/([1-9]\d{0,11})\/?$/.exec(path) : null;
  return vimeo ? 'https://vimeo.com/'+vimeo[1] : '';
}

export const twitchPrefix='https://www.twitch.tv/';
const reservedTwitch=new Set(('directory videos settings login logout signup downloads search subscriptions payments wallet jobs '+
  'drops inventory store turbo popout embed clip clips oauth oauth2 activate accounts dashboard moderator friends messages '+
  'whispers notifications following browse products account creatorcamp redirects redirect prime bits teams team').split(' '));
export function channelURL(raw) {
  const {host,path}=parts(raw);
  if (host==='kick.com'||host==='www.kick.com') {
    const name=/^\/([a-z0-9_][a-z0-9_-]{0,24})\/?$/i.exec(path)?.[1]?.toLowerCase();
    if(!name||reservedTwitch.has(name)||/^(api|admin|auth|browse|categories|category|clips|community|dashboard|embed|explore|following|help|legal|live|login|moderation|oauth|privacy|register|search|settings|signup|support|terms|video|videos)$/.test(name))return '';
    return 'https://kick.com/'+name;
  }
  if (['twitch.tv','www.twitch.tv','m.twitch.tv'].includes(host)) {
    const name=/^\/([a-z0-9_]{1,25})\/?$/i.exec(path)?.[1]?.toLowerCase();
    return name && !reservedTwitch.has(name) ? twitchPrefix+name : '';
  }
  if (!['youtube.com','www.youtube.com','m.youtube.com'].includes(host)) return '';
  const handle=/^\/@([a-z0-9](?:[a-z0-9_.-]{0,28}[a-z0-9])?)\/?$/i.exec(path)?.[1];
  if (handle&&!handle.includes('..')) return 'https://www.youtube.com/@'+handle.toLowerCase();
  const channel=/^\/channel\/(UC[\w-]{22})\/?$/.exec(path)?.[1];
  return channel ? 'https://www.youtube.com/channel/'+channel : '';
}

const steamCDNs=new Set(['cdn.cloudflare.steamstatic.com','shared.fastly.steamstatic.com',
  'shared.akamai.steamstatic.com','cdn.akamai.steamstatic.com']);
export const youtubeID=trailer=>/^https:\/\/www\.youtube\.com\/watch\?v=([\w-]{11})$/.exec(trailer)?.[1];

// A hostname alone is insufficient. Bind thumbnails to the submitted video
// or app. itch.zone's first segment encodes an image record, not a fetch URL.
export function canonicalCover(raw,content) {
  const {host,path}=parts(raw);
  if (host==='img.itch.zone') {
    // Some itch CDN signatures contain percent-encoded base64 characters.
    // Permit them only in the opaque image key, never in a route or host.
    const m=/^\/([a-zA-Z0-9_-]{8,64}(?:(?:=|%3[Dd]){1,2})?)\/(original|[1-9]\d{0,3}x[1-9]\d{0,3}(?:%23[cp])?)\/((?:[a-zA-Z0-9_+-]|%2[BbFf]){3,64}\.(?:jpg|jpeg|png|webp))$/.exec(path);
    if (!m) return '';
    const token=m[1].replace(/%3d/ig,'=');
    let decoded;
    try { decoded=atob(token); } catch { return ''; }
    if (!/^img\/[1-9]\d{0,17}\.(png|jpg|jpeg|webp)$/i.test(decoded)) return '';
    const id=btoa(decoded);
    if (id.replace(/=+$/,'')!==token.replace(/=+$/,'')) return '';
    const signature=m[3].replace(/%2[bf]/gi,part=>part.toUpperCase()).replaceAll('+','%2B');
    return 'https://img.itch.zone/'+id+'/'+m[2]+'/'+signature;
  }
  if (host==='i.ytimg.com') {
    const match=/^\/vi\/([\w-]{11})\/(?:default|hqdefault|mqdefault|sddefault|maxresdefault)\.jpg$/.exec(path);
    if (!match || (content && match[1]!==youtubeID(content.trailer))) return '';
    return 'https://i.ytimg.com'+path;
  }
  if (steamCDNs.has(host)) {
    const match=/^\/(?:store_item_assets\/)?steam\/apps\/([1-9]\d{0,9})\/(?:[a-f0-9]{40}\/)?(?:header|capsule_231x87|capsule_467x181|capsule_616x353|library_600x900|library_hero)\.(?:jpg|png|webp)$/.exec(path);
    if (!match || (content && content.steam!=='https://store.steampowered.com/app/'+match[1])) return '';
    return 'https://'+host+path;
  }
  return '';
}

export function coverURL(raw, content) {
  const id=youtubeID(content.trailer);
  return canonicalCover(raw || (id ? 'https://i.ytimg.com/vi/'+id+'/hqdefault.jpg' : ''),content);
}
