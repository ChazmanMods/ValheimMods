"""Run from any directory with Python 3.10+ and PyYAML 6. No network or credentials."""
import contextlib, io, json, os, tempfile, unittest
from pathlib import Path
from unittest.mock import patch, MagicMock
import yaml

root=Path(__file__).resolve().parents[2]
workflow=yaml.load((root/'.github/workflows/discord-issues.yml').read_text(encoding='utf-8'), Loader=yaml.BaseLoader)
form=yaml.safe_load((root/'.github/ISSUE_TEMPLATE/bug.yml').read_text(encoding='utf-8'))
job=workflow['jobs']['alert']
router,send=[s['run'] for s in job['steps']]
mods=form['body'][1]['attributes']['options'][:-1]
legacy=[[12,"RunicCharacterVault: Management during mod updates"],[11,"RunicProduction 2.3.4 disables itself on Valheim 1.0.21 — CookingStation.SetSlot gained a `long sender` parameter"],[10,"Water garden stones float"],[9,"MultiUserChest fails to patch InventoryGui.UpdateContainer when Runic Storage loads first — chests stay owner-locked"],[8,"Water Garden - Removing a pond did not reset terrain"],[7,"Runic Portal - Usability (Selected: none)"],[6,"Runic Portal - Usability (Save and Cancel Click)"],[5,"Runic Portal - Usability (mouse control)"],[4,"Runic Portal - Usability (Network Name)"],[2,"Output falls back to world-drop when the persisted ZDO owner is offline (links intact, re-link does not help)"],[1,"[Feature Request] all in one Runic Mods"]]
answers={1:'RunicModSuite',2:'RunicProduction',4:'RunicPortals',5:'RunicPortals',6:'RunicPortals',7:'RunicPortals',8:'ArcaneDecor_WaterGardens',9:'RunicStorage',10:'ArcaneDecor_WaterGardens',11:'RunicProduction',12:'RunicCharacterVault'}
primary='https://discord.com/api/webhooks/123/mock_PRIMARY'
fallback='https://discord.com/api/webhooks/456/mock_FALLBACK'

def exercise(title='RunicStorage',number=52,labels=(),body='',kind='issues',action='opened',dest=None,
             url=primary,rescue=fallback,status=(200,),ambiguous=False):
    e={'issue':{'number':number,'labels':[{'name':s} for s in labels], 'title':title, 'body':body},
       'sender':{'login':'player'}, 'action':action, 'comment':{'id':483,'body':'do-not-forward'},'inputs':{'destination':dest}}
    if kind=='workflow_dispatch': del e['issue']
    with tempfile.TemporaryDirectory() as d:
        event=Path(d)/'event'; out=Path(d)/'out'
        event.write_text(json.dumps(e))
        env={'GITHUB_EVENT_PATH':str(event),'GITHUB_EVENT_NAME':kind,'GITHUB_OUTPUT':str(out),'PRIMARY':url,'FALLBACK':rescue}
        log=io.StringIO()
        with patch.dict(os.environ,env,clear=True),patch('http.client.HTTPSConnection') as conn,patch('time.sleep'),contextlib.redirect_stdout(log):
            exec(compile(router,'route','exec'),{})
            selections=dict(l.split('=',1) for l in out.read_text().splitlines())
            os.environ['ROUTE']=selections['route']
            conn.return_value.getresponse.side_effect=[MagicMock(status=s,read=lambda:b'{"retry_after":0.01}') for s in status]
            if ambiguous: conn.return_value.request.side_effect=TimeoutError('secret-path')
            exec(compile(send,'deliver','exec'),{})
            calls=conn.return_value.request.call_args_list
            assert all(c.args[0]=='discord.com' for c in conn.call_args_list)
            assert not any(s in log.getvalue() for s in ('mock_PRIMARY','mock_FALLBACK'))
            return selections,[c.args[1] for c in calls],json.loads(calls[-1].kwargs['body'])

class AlertTests(unittest.TestCase):
    def test_triggers(self):
        self.assertEqual(workflow['permissions'],{})
        self.assertEqual(workflow['on']['issue_comment']['types'],['created'])
        self.assertEqual(workflow['on']['issues']['types'],['opened','reopened'])
        self.assertIn('!github.event.issue.pull_request',job['if'])
        self.assertIn("github.event.sender.type != 'Bot'",job['if'])
        self.assertIn("refs/heads/main",job['if'])
        self.assertEqual(workflow['on']['workflow_dispatch']['inputs']['destination']['options'],['Fallback']+mods)
        self.assertEqual(form['labels'],['bug'])
        self.assertEqual(len(set(mods)),27)
    def test_legacy(self):
        for n,t in legacy:
            with self.subTest(issue=n):
                self.assertEqual(exercise(t,n,kind='issue_comment',action='created')[0]['route'],answers[n])
    def test_each_package(self):
        for m in mods:
            for kw in [dict(title='[Bug] '+m+' stops'),dict(body='### Affected mod\r\n\r\n'+m+'\r\n\r\n### Versions'),
                       dict(kind='workflow_dispatch',dest=m),dict(labels=['mod: '+m])]:
                with self.subTest(mod=m,case=kw):
                    info=exercise(**kw)[0]
                    self.assertEqual(info['route'],m)
                    self.assertEqual(info['secret'],'DISCORD_'+m.replace('ArcaneDecor_','').replace('_','').upper())
    def test_unknown_or_multiple(self):
        for t in ['My character', 'RunicStorage + RunicCrafting','NotRunicInventory','RunicStorageNetwork']:
            self.assertEqual(exercise(t)[0]['route'],'Fallback')
        self.assertEqual(exercise(body='### Affected mod\n\nOther or multiple')[0]['route'],'Fallback')
    def test_explicit_override(self):
        self.assertEqual(exercise(number=8,labels=['mod:RunicInventory'])[0]['route'],'RunicInventory')
    def test_singular_and_spacing(self):
        self.assertEqual(exercise('Water Garden - uneditable')[0]['route'],'ArcaneDecor_WaterGardens')
        self.assertEqual(exercise('Runic Portal picker')[0]['route'],'RunicPortals')
        self.assertEqual(exercise('Build Camera unlocks')[0]['route'],'RunicBuildCamera')
    def test_untrusted_and_comment(self):
        info,paths,p=exercise('@everyone \n RunicStorage $(uname) '+('🔥'*800),body='private-log',kind='issue_comment',action='created')
        self.assertEqual(p['allowed_mentions'],{'parse':[]})
        self.assertNotIn('do-not-forward',str(p)); self.assertNotIn('private-log',str(p))
        self.assertTrue(p['embeds'][0]['url'].endswith('/issues/52#issuecomment-483'))
        self.assertLess(len(p['embeds'][0]['title'].encode('utf-16-le'))//2,256)
        self.assertEqual(paths,['/api/webhooks/123/mock_PRIMARY?wait=true'])
    def test_fallback(self):
        for url in ['',primary+'/github','https://example.org/not-discord']:
            self.assertEqual(exercise(url=url)[1],['/api/webhooks/456/mock_FALLBACK?wait=true'])
        for code in [401,404,500]:
            self.assertEqual(len(exercise(status=(code,200))[1]),2)
    def test_rate_limit(self):
        paths=exercise(status=(429,200))[1]
        self.assertEqual(paths[0],paths[1])
    def test_fail_closed(self):
        for kw in [dict(url='',rescue=''),dict(status=(403,403)),dict(ambiguous=True),dict(kind='workflow_dispatch',dest='SSH_TOKEN')]:
            with self.assertRaises(SystemExit) as err:exercise(**kw)
            self.assertNotIn('mock_',str(err.exception))
            self.assertNotIn('secret-path',str(err.exception))
    def test_reopen(self):
        self.assertIn('Reopened',exercise(action='reopened')[2]['embeds'][0]['author']['name'])
if __name__=='__main__':unittest.main(verbosity=2)
